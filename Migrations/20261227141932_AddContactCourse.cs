using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASPDOTNET.Migrations
{
    /// <inheritdoc />
    public partial class AddContactCourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "ContactThreads",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemName",
                table: "ContactThreads",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "ContactThreads");

            migrationBuilder.DropColumn(
                name: "ItemName",
                table: "ContactThreads");
        }
    }
}
