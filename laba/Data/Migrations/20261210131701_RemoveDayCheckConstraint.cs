using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace laba.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDayCheckConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_semester_snapshots_day",
                table: "semester_snapshots");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_semester_snapshots_day",
                table: "semester_snapshots",
                sql: "day >= 0");
        }
    }
}
