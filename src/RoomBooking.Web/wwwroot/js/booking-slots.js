(() => {
    const roomInput = document.getElementById("roomId");
    const dateInput = document.getElementById("dateRome");
    const startInput = document.getElementById("startTimeRome");
    const endInput = document.getElementById("endTimeRome");
    const statusEl = document.getElementById("slotsStatus");
    const containerEl = document.getElementById("slotsContainer");
    const refreshBtn = document.getElementById("refreshSlotsBtn");

  
    if (window.jQuery && jQuery.validator && jQuery.validator.methods) {
        const originalStep = jQuery.validator.methods.step;
        jQuery.validator.methods.step = function (value, element, param) {
            if (element && element.type === "time") {
                return true;
            }
            return originalStep ? originalStep.call(this, value, element, param) : true;
        };
    }

    if (!roomInput || !dateInput || !startInput || !endInput || !statusEl || !containerEl) {
        return;
    }

    const roomId = roomInput.value;

    const pad = (n) => String(n).padStart(2, "0");

    const toMinutes = (hhmm) => {
        const parts = hhmm.split(":");
        return Number(parts[0]) * 60 + Number(parts[1]);
    };

    const toHHMM = (mins) => `${pad(Math.floor(mins / 60))}:${pad(mins % 60)}`;

    const isWeekday = (dateStr) => {
        if (!dateStr) return false;
        const parts = dateStr.split("-").map(Number);
        const day = new Date(Date.UTC(parts[0], parts[1] - 1, parts[2])).getUTCDay();
        return day >= 1 && day <= 5;
    };

    const loadSlots = async () => {
        const dateStr = dateInput.value;
        containerEl.innerHTML = "";

        if (!dateStr) {
            statusEl.textContent = "Select a date first.";
            return;
        }

        if (!isWeekday(dateStr)) {
            statusEl.textContent = "Bookings are only available Monday–Friday (08:00–20:00 Europe/Rome).";
            return;
        }

        statusEl.textContent = "Loading existing bookings...";

        try {
            const url = `/api/bookings?roomId=${encodeURIComponent(roomId)}&date=${encodeURIComponent(dateStr)}`;
            const resp = await fetch(url, { headers: { Accept: "application/json" } });

            if (!resp.ok) {
                statusEl.textContent = `Could not load bookings (HTTP ${resp.status}). You can still enter time manually.`;
                return;
            }

            const bookings = await resp.json();
            const fmt = new Intl.DateTimeFormat("en-GB", {
                timeZone: "Europe/Rome",
                hour: "2-digit",
                minute: "2-digit",
                hour12: false
            });

            const busy = (Array.isArray(bookings) ? bookings : [])
                .filter((b) => b.status === 0 || String(b.status).toLowerCase() === "active")
                .map((b) => {
                    const start = new Date(b.startTimeUtc ?? b.startTime);
                    const end = new Date(b.endTimeUtc ?? b.endTime);
                    return [toMinutes(fmt.format(start)), toMinutes(fmt.format(end))];
                });

            const workStart = 8 * 60;
            const workEnd = 20 * 60;
            const step = 60;
            let freeCount = 0;

            for (let t = workStart; t + step <= workEnd; t += step) {
                const slotEnd = t + step;
                const overlaps = busy.some(([bs, be]) => t < be && slotEnd > bs);
                if (overlaps) continue;

                freeCount++;
                const startStr = toHHMM(t);
                const endStr = toHHMM(slotEnd);

                const btn = document.createElement("button");
                btn.type = "button";
                btn.className = "btn btn-sm btn-outline-primary";
                btn.textContent = `${startStr} – ${endStr}`;
                btn.addEventListener("click", () => {
                    startInput.value = startStr;
                    endInput.value = endStr;
                });
                containerEl.appendChild(btn);
            }

            statusEl.textContent = freeCount > 0
                ? `Free 1h windows for ${dateStr} (click to fill):`
                : `No free 1h windows left for ${dateStr}.`;
        } catch {
            statusEl.textContent = "Network error while loading slots. You can still enter time manually.";
        }
    };

    dateInput.addEventListener("change", loadSlots);
    if (refreshBtn) {
        refreshBtn.addEventListener("click", loadSlots);
    }
    loadSlots();
})();
