using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppApi.Migrations
{
    /// <inheritdoc />
    public partial class initEmployeesData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "Employees",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AddressLine1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AddressLine2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Suburb = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Postcode = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    State = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            // Seed Users
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Users",
                columns: new[] { "Username", "PasswordHash", "Email", "FullName", "CreatedDate", "IsActive" },
                values: new object[,]
                {
                    { "admin", "XohImNooBHFR0OVvjcYpJ3NgPQ1qq73WKhHvch0VQtg=", "admin@company.com", "System Administrator", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), true },
                });

            // Seed Employees
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Employees",
                columns: new[] { "FirstName", "LastName", "DateOfBirth", "AddressLine1", "AddressLine2", "Suburb", "Postcode", "State", "CreatedDate", "ModifiedDate" },
                values: new object[,]
                {
                    { "Sarah", "Johnson", new DateTime(1985, 3, 15), "123 George Street", "Suite 200", "Sydney", "2000", "NSW", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Michael", "Chen", new DateTime(1990, 7, 22), "456 Collins Street", null, "Melbourne", "3000", "VIC", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Emma", "Williams", new DateTime(1988, 11, 8), "789 Queen Street", "Level 5", "Brisbane", "4000", "QLD", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "James", "Brown", new DateTime(1992, 5, 30), "321 King William Street", null, "Adelaide", "5000", "SA", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Olivia", "Davis", new DateTime(1987, 9, 14), "654 St Georges Terrace", "Floor 12", "Perth", "6000", "WA", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Daniel", "Wilson", new DateTime(1995, 1, 19), "147 North Terrace", null, "Adelaide", "5000", "SA", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Sophia", "Martinez", new DateTime(1991, 4, 25), "258 Pitt Street", "Unit 8", "Sydney", "2000", "NSW", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Liam", "Taylor", new DateTime(1989, 12, 3), "369 Bourke Street", null, "Melbourne", "3000", "VIC", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Ava", "Anderson", new DateTime(1993, 6, 18), "85 Elizabeth Street", "Level 3", "Sydney", "2000", "NSW", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Noah", "Thomas", new DateTime(1986, 2, 9), "192 Flinders Street", null, "Melbourne", "3000", "VIC", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Isabella", "Jackson", new DateTime(1994, 8, 27), "301 Ann Street", "Suite 15", "Brisbane", "4000", "QLD", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Mason", "White", new DateTime(1991, 10, 12), "57 Grenfell Street", null, "Adelaide", "5000", "SA", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Mia", "Harris", new DateTime(1988, 4, 5), "214 Murray Street", "Floor 8", "Perth", "6000", "WA", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Ethan", "Martin", new DateTime(1996, 12, 21), "43 Hunter Street", null, "Sydney", "2000", "NSW", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Charlotte", "Thompson", new DateTime(1987, 7, 14), "178 La Trobe Street", "Level 6", "Melbourne", "3000", "VIC", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Lucas", "Garcia", new DateTime(1992, 1, 30), "96 Eagle Street", null, "Brisbane", "4000", "QLD", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Amelia", "Lee", new DateTime(1990, 9, 8), "128 Pirie Street", "Suite 4", "Adelaide", "5000", "SA", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Benjamin", "Walker", new DateTime(1989, 5, 16), "337 Hay Street", null, "Perth", "6000", "WA", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Harper", "Hall", new DateTime(1994, 11, 23), "265 Castlereagh Street", "Level 11", "Sydney", "2000", "NSW", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Alexander", "Allen", new DateTime(1986, 3, 7), "412 Swanston Street", null, "Melbourne", "3000", "VIC", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Evelyn", "Young", new DateTime(1993, 8, 19), "189 Adelaide Street", "Floor 2", "Brisbane", "4000", "QLD", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Henry", "King", new DateTime(1991, 6, 11), "75 Currie Street", null, "Adelaide", "5000", "SA", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Abigail", "Wright", new DateTime(1988, 12, 4), "458 Wellington Street", "Suite 9", "Perth", "6000", "WA", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Jack", "Lopez", new DateTime(1995, 2, 28), "91 York Street", null, "Sydney", "2000", "NSW", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Emily", "Hill", new DateTime(1987, 10, 15), "223 Spencer Street", "Level 7", "Melbourne", "3000", "VIC", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Sebastian", "Scott", new DateTime(1992, 4, 3), "156 Charlotte Street", null, "Brisbane", "4000", "QLD", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "Ella", "Green", new DateTime(1990, 7, 25), "88 Hindley Street", "Unit 12", "Adelaide", "5000", "SA", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "William", "Adams", new DateTime(1989, 1, 17), "512 Barrack Street", null, "Perth", "6000", "WA", new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "dbo");
        }
    }
}
