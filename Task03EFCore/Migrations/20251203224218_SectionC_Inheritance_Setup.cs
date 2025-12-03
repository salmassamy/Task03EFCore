using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task03EFCore.Migrations
{
    /// <inheritdoc />
    public partial class SectionC_Inheritance_Setup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "ProductSequence");

            migrationBuilder.CreateTable(
                name: "Books_TPC",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [ProductSequence]"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books_TPC", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Electronics_TPC",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [ProductSequence]"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Electronics_TPC", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Payments_TPT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments_TPT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles_TPH",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Speed = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles_TPH", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CashPayments_TPT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashPayments_TPT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CashPayments_TPT_Payments_TPT_Id",
                        column: x => x.Id,
                        principalTable: "Payments_TPT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CreditCardPayments_TPT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditCardPayments_TPT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreditCardPayments_TPT_Payments_TPT_Id",
                        column: x => x.Id,
                        principalTable: "Payments_TPT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Books_TPC");

            migrationBuilder.DropTable(
                name: "CashPayments_TPT");

            migrationBuilder.DropTable(
                name: "CreditCardPayments_TPT");

            migrationBuilder.DropTable(
                name: "Electronics_TPC");

            migrationBuilder.DropTable(
                name: "Vehicles_TPH");

            migrationBuilder.DropTable(
                name: "Payments_TPT");

            migrationBuilder.DropSequence(
                name: "ProductSequence");
        }
    }
}
