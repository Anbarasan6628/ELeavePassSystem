using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ELeavePass.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedCompleteData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Users_FacultyId",
                table: "Students");

            // STEP 1: Insert Department 4 FIRST (User Id=5 will reference DepartmentId=4)
            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[] { 4, "CIVIL", "Civil" });

            // STEP 2: Insert new Users 7-14 (all departments they reference now exist)
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "DepartmentId", "Email", "Name", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { 7,  1, "faculty2@anna.edu", "Mr. P. Kumar",     "$2a$11$8RD1S17aOoUNqlr0QL2f4.s5M56Em6kycupMVZT9xTFdZl/Kom0xq", "Faculty" },
                    { 8,  2, "faculty3@anna.edu", "Mrs. R. Lakshmi",  "$2a$11$vPfll2eTsZW.ZMOlkRQqY.4xGUo3PqqBN77O0.SLcQulNF6vOA0qe", "Faculty" },
                    { 9,  2, "faculty4@anna.edu", "Mr. S. Arun",      "$2a$11$b4jwuvFftsf261qgr0/At.bqohd/A4DpVWxTx8WG1EzACb.jfaLni",  "Faculty" },
                    { 10, 1, "student1@anna.edu", "Bachhu Yogishwar", "$2a$11$4dRypxuCl6QcE5cPzGKaU.6vxfQvoUZipr8hPgfM8dwQ/L74pTXf6", "Student" },
                    { 11, 1, "student2@anna.edu", "Boge Shiva Teja",  "$2a$11$plVqxzQAPYOmCgmOJqQNeeWBlMnMqJqeXHoVHmusLsWlgvUes/L26",  "Student" },
                    { 12, 1, "student3@anna.edu", "Avula Adharsh",    "$2a$11$sfVgGuTpk2kEbwf9oC/R5O5iiGY84gj4b43pt3YjwYDYTPbXExR5a", "Student" },
                    { 13, 2, "student4@anna.edu", "Ravi Kumar",       "$2a$11$CM7tHtke8xrFqp7RYswkPOBpbxOEvSWO1ab/s2vmBFTxu8SkOqPB2",  "Student" },
                    { 14, 3, "student5@anna.edu", "Kiran Reddy",      "$2a$11$fqP31HRn9mb4IJnRc0F6Ney6WqXbcQnnUIc7vjxhTzy0tTqDiXqce", "Student" }
                });

            // STEP 3: Update existing Users 1-6
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$C01f2IbMgv57wxYLWqoQmO7twez6UanXM8pXSppr.P/v0at5LCUsq");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "hod.cse@anna.edu", "$2a$11$9NVw7624WNF9bLgY8oTi9uBbbUlMwLcjssmg5ANoMikhSyrgW/Aje" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DepartmentId", "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { 2, "hod.ece@anna.edu", "Dr. S. Meenakshi", "$2a$11$DN7N2EIIb78LX/bx1yYMIeKkZtCkYdZcXmcnasrWB2OvYndqILV1W", "HOD" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DepartmentId", "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { 3, "hod.mech@anna.edu", "Dr. P. Venkatesh", "$2a$11$pMBaTJuSYONj/Oml7J6RCeO1hkiRSBzMVrh/3KPpRFYUdqHAQiG9a", "HOD" });

            // DepartmentId=4 (CIVIL) exists from STEP 1
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "DepartmentId", "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { 4, "hod.civil@anna.edu", "Dr. K. Ramesh", "$2a$11$i698tfdkDPgZ9305HdV/tO6suD3YnqLjURJ4lgXMdBieRjalgBJ7.", "HOD" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { "faculty1@anna.edu", "Mrs. K. Shirisha", "$2a$11$Fmde0i5kzzcDxbz3zo48Q.gYYPZ8Vf4qSr6Nh4gYmv.eswTahx4Ma", "Faculty" });

            // STEP 4: Update existing Students 1-3 (UserId 10/11/12 and FacultyId 6/7 now exist)
            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DepartmentId", "FacultyId", "UserId" },
                values: new object[] { 1, 6, 10 });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DepartmentId", "FacultyId", "UserId" },
                values: new object[] { 1, 6, 11 });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DepartmentId", "FacultyId", "UserId" },
                values: new object[] { 1, 7, 12 });

            // STEP 5: Insert new Students 4 & 5 (UserId 13/14 and FacultyId 8 now exist)
            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "DepartmentId", "FacultyId", "GuardianEmail", "GuardianName", "GuardianPhone", "RollNumber", "UserId", "Year" },
                values: new object[,]
                {
                    { 4, 2, 8,    "guardian4@gmail.com", "Kumar Sr.", "9876543213", "226360101L", 13, 2 },
                    { 5, 3, null, "guardian5@gmail.com", "Reddy Sr.", "9876543214", "226360201L", 14, 2 }
                });

            // STEP 6: Insert Attendances for Students 1-3
            migrationBuilder.InsertData(
                table: "Attendances",
                columns: new[] { "Id", "Date", "IsPresent", "StudentId", "Subject" },
                values: new object[,]
                {
                    { 1,  new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "Mathematics" },
                    { 2,  new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "Mathematics" },
                    { 3,  new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, "Mathematics" },
                    { 4,  new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "Mathematics" },
                    { 5,  new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "Mathematics" },
                    { 6,  new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "Data Structures" },
                    { 7,  new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "Data Structures" },
                    { 8,  new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "Data Structures" },
                    { 9,  new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "Data Structures" },
                    { 10, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, "Data Structures" },
                    { 11, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "DBMS" },
                    { 12, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, "DBMS" },
                    { 13, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "DBMS" },
                    { 14, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "DBMS" },
                    { 15, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "DBMS" },
                    { 16, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, "OS" },
                    { 17, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, "OS" },
                    { 18, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "OS" },
                    { 19, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, "OS" },
                    { 20, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  1, "OS" },
                    { 21, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  2, "Mathematics" },
                    { 22, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, "Mathematics" },
                    { 23, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, "Mathematics" },
                    { 24, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, "Mathematics" },
                    { 25, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  2, "Mathematics" },
                    { 26, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  2, "Data Structures" },
                    { 27, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, "Data Structures" },
                    { 28, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, "Data Structures" },
                    { 29, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  2, "Data Structures" },
                    { 30, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, "Data Structures" },
                    { 31, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, "DBMS" },
                    { 32, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, "DBMS" },
                    { 33, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  2, "DBMS" },
                    { 34, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, "DBMS" },
                    { 35, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, "DBMS" },
                    { 36, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "Mathematics" },
                    { 37, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "Mathematics" },
                    { 38, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "Mathematics" },
                    { 39, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "Mathematics" },
                    { 40, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 3, "Mathematics" },
                    { 41, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "Data Structures" },
                    { 42, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "Data Structures" },
                    { 43, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 3, "Data Structures" },
                    { 44, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "Data Structures" },
                    { 45, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "Data Structures" },
                    { 46, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "DBMS" },
                    { 47, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "DBMS" },
                    { 48, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "DBMS" },
                    { 49, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  3, "DBMS" },
                    { 50, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 3, "DBMS" }
                });

            // STEP 7: Insert Attendances for Student 4 (Student 4 now exists)
            migrationBuilder.InsertData(
                table: "Attendances",
                columns: new[] { "Id", "Date", "IsPresent", "StudentId", "Subject" },
                values: new object[,]
                {
                    { 51, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  4, "Circuit Theory" },
                    { 52, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  4, "Circuit Theory" },
                    { 53, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 4, "Circuit Theory" },
                    { 54, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  4, "Circuit Theory" },
                    { 55, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  4, "Circuit Theory" },
                    { 56, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 4, "Electronics" },
                    { 57, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 4, "Electronics" },
                    { 58, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 4, "Electronics" },
                    { 59, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true,  4, "Electronics" },
                    { 60, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 4, "Electronics" }
                });

            // STEP 8: Re-add the FK
            migrationBuilder.AddForeignKey(
                name: "FK_Students_Users_FacultyId",
                table: "Students",
                column: "FacultyId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Users_FacultyId",
                table: "Students");

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Attendances",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DepartmentId", "FacultyId", "UserId" },
                values: new object[] { 0, null, 4 });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DepartmentId", "FacultyId", "UserId" },
                values: new object[] { 0, null, 5 });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DepartmentId", "FacultyId", "UserId" },
                values: new object[] { 0, null, 6 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$aIPHUWm1rJmdr2n/gW8DIuJZxMYUWXvaj/oAva4G4.pu1j4mDyuGi");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "hod@anna.edu", "$2a$11$MVul5lX6gPxSVffDqmoysO.89tMGSllLHK2Ivo0U6o5TN7kN.DhwC" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DepartmentId", "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { 1, "faculty@anna.edu", "Mrs. K. Shirisha", "$2a$11$IFu6NWtMTh6.83pWc8hV4OwSo8pnwBdCQ1gBkGsyjy6gezv3X8gC6", "Faculty" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DepartmentId", "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { 1, "student1@anna.edu", "Bachhu Yogishwar", "$2a$11$DixV2P3/OsIuRszCiZtww.K3Qu8V.bUEfJIvwPswzwM8yJatnuDlO", "Student" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "DepartmentId", "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { 1, "student2@anna.edu", "Boge Shiva Teja", "$2a$11$Fgev7rxtSwtgwBR8c4KIruplIOgFMXA8.CbgNCxl2ic3nJatihUAu", "Student" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Email", "Name", "PasswordHash", "Role" },
                values: new object[] { "student3@anna.edu", "Avula Adharsh", "$2a$11$.G/REhUYjBkMVDshUC8BpOBOhL9V8T/yu.LKZyhM1EUwcKDOcUdb6", "Student" });

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Users_FacultyId",
                table: "Students",
                column: "FacultyId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
