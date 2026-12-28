using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASPDOTNET.Migrations
{
    /// <inheritdoc />
    public partial class AddContactTeacherGmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CourseId",
                table: "ContactThreads",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "ContactSocials",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TeacherUserId",
                table: "ContactMessages",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FoundAt",
                table: "ContactEmails",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FoundFrom",
                table: "ContactEmails",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContactThreads_CourseId",
                table: "ContactThreads",
                column: "CourseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ContactThreads_CourseId",
                table: "ContactThreads");

            migrationBuilder.DropColumn(
                name: "CourseId",
                table: "ContactThreads");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "ContactSocials");

            migrationBuilder.DropColumn(
                name: "TeacherUserId",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "FoundAt",
                table: "ContactEmails");

            migrationBuilder.DropColumn(
                name: "FoundFrom",
                table: "ContactEmails");
        }
    }
}
