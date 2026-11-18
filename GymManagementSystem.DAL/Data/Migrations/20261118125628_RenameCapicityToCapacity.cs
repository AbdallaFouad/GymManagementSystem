using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagementSystem.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameCapicityToCapacity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CapacityCheck",
                table: "Sessions");

            migrationBuilder.RenameColumn(
                name: "Capicity",
                table: "Sessions",
                newName: "Capacity");

            migrationBuilder.AddCheckConstraint(
                name: "CapacityCheck",
                table: "Sessions",
                sql: "[Capacity] BETWEEN 1 AND 25");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CapacityCheck",
                table: "Sessions");

            migrationBuilder.RenameColumn(
                name: "Capacity",
                table: "Sessions",
                newName: "Capicity");

            migrationBuilder.AddCheckConstraint(
                name: "CapacityCheck",
                table: "Sessions",
                sql: "[Capicity] BETWEEN 1 AND 25");
        }
    }
}
