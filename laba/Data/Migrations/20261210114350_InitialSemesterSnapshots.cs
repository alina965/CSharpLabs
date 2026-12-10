using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace laba.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialSemesterSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "semester_snapshots",
                columns: table => new
                {
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    day = table.Column<int>(type: "integer", nullable: false),
                    state = table.Column<string>(type: "jsonb", nullable: false),
                    saved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_semester_snapshots", x => new { x.session_id, x.day });
                    table.CheckConstraint("CK_semester_snapshots_day", "day >= 0");
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "semester_snapshots");
        }
    }
}
