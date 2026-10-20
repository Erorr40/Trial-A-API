using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Trial_A.Migrations
{
    /// <inheritdoc />
    public partial class dataseeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "ApplicationUserId", "CreatedAt", "Email", "Name", "Password", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 9, 29, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2579), "ahmed@ex.com", "Ahmed Hassan", "123456", 0 },
                    { 2, new DateTime(2026, 10, 2, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2627), "sara@ex.com", "Sara Mohamed", "123456", 1 },
                    { 3, new DateTime(2026, 9, 9, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2630), "omar@ex.com", "Omar Ali", "123456", 2 }
                });

            migrationBuilder.InsertData(
                table: "CandidateProfiles",
                columns: new[] { "CandidateProfileId", "Phone", "ResumeUrl", "Skill", "UserId", "YearsOfExperience" },
                values: new object[,]
                {
                    { 1, "01012345678", "example.com/resume1", "ASP.NET Core", 1, 3 },
                    { 2, "01087654321", "example.com/resume2", "Java", 2, 2 },
                    { 3, "01098765432", "example.com/resume3", "Python", 3, 3 }
                });

            migrationBuilder.InsertData(
                table: "Companys",
                columns: new[] { "CompanyId", "Description", "Location", "Name", "UserId", "Website" },
                values: new object[,]
                {
                    { 1, "Software development company", "Cairo", "Tech Solutions", 1, "https://techsolutions.example.com" },
                    { 2, "IT consulting company", "Giza", "Future Systems", 2, "https://futuresystems.example.com" },
                    { 3, "Digital services company", "Alexandria", "Digital Works", 3, "https://digitalworks.example.com" }
                });

            migrationBuilder.InsertData(
                table: "Jobs",
                columns: new[] { "JobId", "CompanyId", "Deadline", "Description", "EmploymenyType", "Location", "PostedDate", "Salary", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 10, 29, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2888), "Develop Apis using ASP.NET Core", 0, "Cairo", new DateTime(2026, 10, 4, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2883), 30000m, 0, "Backend Developer" },
                    { 2, 2, new DateTime(2026, 11, 8, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2893), "Develop web interfaces", 0, "Giza", new DateTime(2026, 9, 24, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2891), 25000m, 0, "Frontend Developer" },
                    { 3, 3, new DateTime(2026, 11, 18, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2898), "Test software applications", 2, "Alexandria", new DateTime(2026, 10, 9, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2897), 20000m, 0, "Software Tester" }
                });

            migrationBuilder.InsertData(
                table: "Applications",
                columns: new[] { "applicationId", "CandidateProfileId", "CoverLetter", "JobId", "Status", "applicationDate" },
                values: new object[,]
                {
                    { 1, 1, "Interested in backend development", 1, 0, new DateTime(2026, 10, 9, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2922) },
                    { 2, 2, "Experienced in web technologies", 2, 1, new DateTime(2026, 10, 7, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2926) },
                    { 3, 3, "Interested in software quality", 3, 2, new DateTime(2026, 10, 15, 10, 51, 45, 53, DateTimeKind.Local).AddTicks(2930) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Applications",
                keyColumn: "applicationId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Applications",
                keyColumn: "applicationId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Applications",
                keyColumn: "applicationId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CandidateProfiles",
                keyColumn: "CandidateProfileId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CandidateProfiles",
                keyColumn: "CandidateProfileId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CandidateProfiles",
                keyColumn: "CandidateProfileId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "JobId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "JobId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Jobs",
                keyColumn: "JobId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Companys",
                keyColumn: "CompanyId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Companys",
                keyColumn: "CompanyId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Companys",
                keyColumn: "CompanyId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "ApplicationUserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "ApplicationUserId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "ApplicationUserId",
                keyValue: 3);
        }
    }
}
