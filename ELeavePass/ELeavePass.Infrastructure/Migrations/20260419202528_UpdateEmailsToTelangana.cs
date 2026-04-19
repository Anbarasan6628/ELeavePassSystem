using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELeavePass.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEmailsToTelangana : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "admin@telangana.edu", "$2a$11$9cs3oNN2ddHdU/mflCD1du9MScPy6v9eoRXzFs2T6iF1PPMEGYwQm" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "hod.cse@telangana.edu", "$2a$11$kKdxz.lg7G1sxZOk.pvPV.wpRh12XUDiESYrlP57QYaDyApVdc1mW" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "hod.ece@telangana.edu", "$2a$11$hKoKJrdRJ1d0TggrBsFGgeHlG5OlE6/5ZUkO6JhdE5h/r2VDYoGPq" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "hod.mech@telangana.edu", "$2a$11$Na11k0Hw4e3CAuzkXZrHT.5AUIUsuWntSomUB7uyQuwQmOXo1Fvxy" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "hod.civil@telangana.edu", "$2a$11$zCOFGy1wvMaA5xPduqgOy.8icU10YtQSvPG8bwmiI3mRIH8xGAvgq" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "faculty1@telangana.edu", "$2a$11$tFDO/pejO76vCkSNMN4FMeMc4W3GEoFmM0tcysUNdgPFfwnusBtei" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "faculty2@telangana.edu", "$2a$11$4YVclK/HQXe5tazx9Hq3w.RcT94ouYGH8d.uzppDENEFO4ztU7Esq" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "faculty3@telangana.edu", "$2a$11$TUA8pUa4s.QiXX.JIa2BmulG6f60T8Tk.jDHO5FzFyxJIkJZhI0Me" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "faculty4@telangana.edu", "$2a$11$vpRxJ6H/ryUmrdkQteeaM..pduSEEShIvgnLxNKnH6NQU5vuHdOTy" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "student1@telangana.edu", "$2a$11$4wkyMEu7cn7nxHl.PSleSOWGY6v6rVNdOHF4wimqV8N1wIHo22dNa" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "student2@telangana.edu", "$2a$11$Oyjvku2lDORxiajx5NUVAO0YLsvZwOBv2PpFzYgmlpiVk5WjS.cgm" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "student3@telangana.edu", "$2a$11$kBbawJzIgQaGlTEtwwSS7eP2YYmahzICrvKt35.ko1WGk4vcacFQi" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "student4@telangana.edu", "$2a$11$8m8RnWm9IZlU5sNZNkWimuRQx6iLUMqeMSf5ZAXdKUBIEU9toP3AC" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "student5@telangana.edu", "$2a$11$OMxLhK1eBt.9.6KR/E4mXut1XkbzK5VSuK7t4zAiISqp2Z13UxhBW" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "admin@anna.edu", "$2a$11$C01f2IbMgv57wxYLWqoQmO7twez6UanXM8pXSppr.P/v0at5LCUsq" });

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
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "hod.ece@anna.edu", "$2a$11$DN7N2EIIb78LX/bx1yYMIeKkZtCkYdZcXmcnasrWB2OvYndqILV1W" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "hod.mech@anna.edu", "$2a$11$pMBaTJuSYONj/Oml7J6RCeO1hkiRSBzMVrh/3KPpRFYUdqHAQiG9a" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "hod.civil@anna.edu", "$2a$11$i698tfdkDPgZ9305HdV/tO6suD3YnqLjURJ4lgXMdBieRjalgBJ7." });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "faculty1@anna.edu", "$2a$11$Fmde0i5kzzcDxbz3zo48Q.gYYPZ8Vf4qSr6Nh4gYmv.eswTahx4Ma" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "faculty2@anna.edu", "$2a$11$8RD1S17aOoUNqlr0QL2f4.s5M56Em6kycupMVZT9xTFdZl/Kom0xq" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "faculty3@anna.edu", "$2a$11$vPfll2eTsZW.ZMOlkRQqY.4xGUo3PqqBN77O0.SLcQulNF6vOA0qe" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "faculty4@anna.edu", "$2a$11$b4jwuvFftsf261qgr0/At.bqohd/A4DpVWxTx8WG1EzACb.jfaLni" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "student1@anna.edu", "$2a$11$4dRypxuCl6QcE5cPzGKaU.6vxfQvoUZipr8hPgfM8dwQ/L74pTXf6" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "student2@anna.edu", "$2a$11$plVqxzQAPYOmCgmOJqQNeeWBlMnMqJqeXHoVHmusLsWlgvUes/L26" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "student3@anna.edu", "$2a$11$sfVgGuTpk2kEbwf9oC/R5O5iiGY84gj4b43pt3YjwYDYTPbXExR5a" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "student4@anna.edu", "$2a$11$CM7tHtke8xrFqp7RYswkPOBpbxOEvSWO1ab/s2vmBFTxu8SkOqPB2" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "student5@anna.edu", "$2a$11$fqP31HRn9mb4IJnRc0F6Ney6WqXbcQnnUIc7vjxhTzy0tTqDiXqce" });
        }
    }
}
