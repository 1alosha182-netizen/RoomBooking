using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomBooking.Web.Migrations;

/// <inheritdoc />
public partial class _20261226042821_SyncModelChanges : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Bookings_RoomId_StartTime",
            table: "Bookings");

        migrationBuilder.DropIndex(
            name: "IX_Bookings_UserId",
            table: "Bookings");

        migrationBuilder.AlterColumn<bool>(
            name: "IsActive",
            table: "Rooms",
            type: "bit",
            nullable: false,
            oldClrType: typeof(bool),
            oldType: "bit",
            oldDefaultValue: true);

        migrationBuilder.AlterColumn<string>(
            name: "FullName",
            table: "AspNetUsers",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_RoomId_StartTime_EndTime",
            table: "Bookings",
            columns: new[] { "RoomId", "StartTime", "EndTime" });

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_UserId_StartTime_EndTime",
            table: "Bookings",
            columns: new[] { "UserId", "StartTime", "EndTime" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Bookings_RoomId_StartTime_EndTime",
            table: "Bookings");

        migrationBuilder.DropIndex(
            name: "IX_Bookings_UserId_StartTime_EndTime",
            table: "Bookings");

        migrationBuilder.AlterColumn<bool>(
            name: "IsActive",
            table: "Rooms",
            type: "bit",
            nullable: false,
            defaultValue: true,
            oldClrType: typeof(bool),
            oldType: "bit");

        migrationBuilder.AlterColumn<string>(
            name: "FullName",
            table: "AspNetUsers",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_RoomId_StartTime",
            table: "Bookings",
            columns: new[] { "RoomId", "StartTime" });

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_UserId",
            table: "Bookings",
            column: "UserId");
    }
}
