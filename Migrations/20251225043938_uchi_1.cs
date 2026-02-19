using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FitnessZal.Migrations
{
    /// <inheritdoc />
    public partial class uchi_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Aksiya",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nomi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Tavsif = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FoizChegirma = table.Column<int>(type: "int", nullable: false),
                    Rasm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BoshlanishSana = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TugashSana = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Faol = table.Column<bool>(type: "bit", nullable: false),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aksiya", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Aloqa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ism = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Mavzu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Xabar = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Oqilgan = table.Column<bool>(type: "bit", nullable: false),
                    YuborilganSana = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aloqa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Murabbiylar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ism = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Familiya = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Yunalish = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Tajriba = table.Column<int>(type: "int", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rasm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Biografiya = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Faol = table.Column<bool>(type: "bit", nullable: false),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Murabbiylar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tariflar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nomi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Narx = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Muddat = table.Column<int>(type: "int", nullable: false),
                    Tavsif = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Qamrovi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Faol = table.Column<bool>(type: "bit", nullable: false),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tariflar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Xizmatlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nomi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tavsif = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Narx = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Rasm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Faol = table.Column<bool>(type: "bit", nullable: false),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Xizmatlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Mashgulotlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nomi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Sana = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BoshlanishVaqti = table.Column<TimeSpan>(type: "time", nullable: false),
                    TugashVaqti = table.Column<TimeSpan>(type: "time", nullable: false),
                    Tavsif = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaksimalIshtirokchilar = table.Column<int>(type: "int", nullable: false),
                    HozirgiIshtirokchilar = table.Column<int>(type: "int", nullable: false),
                    MurabbiyId = table.Column<int>(type: "int", nullable: false),
                    Faol = table.Column<bool>(type: "bit", nullable: false),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HaftaKuni = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mashgulotlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mashgulotlar_Murabbiylar_MurabbiyId",
                        column: x => x.MurabbiyId,
                        principalTable: "Murabbiylar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Azolar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ism = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Familiya = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TugilganSana = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Jins = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Manzil = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Rasm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AzolikBoshlanganSana = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AzolikTugashSana = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FaolAzolik = table.Column<bool>(type: "bit", nullable: false),
                    TarifId = table.Column<int>(type: "int", nullable: false),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Azolar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Azolar_Tariflar_TarifId",
                        column: x => x.TarifId,
                        principalTable: "Tariflar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AzolikTarixi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AzoId = table.Column<int>(type: "int", nullable: false),
                    TarifId = table.Column<int>(type: "int", nullable: false),
                    TolanganSumma = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TolovSanasi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BoshlanishSana = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TugashSana = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TolovTuri = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Izoh = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    YaratilganVaqt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AzolikTarixi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AzolikTarixi_Azolar_AzoId",
                        column: x => x.AzoId,
                        principalTable: "Azolar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AzolikTarixi_Tariflar_TarifId",
                        column: x => x.TarifId,
                        principalTable: "Tariflar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Aksiya",
                columns: new[] { "Id", "BoshlanishSana", "Faol", "FoizChegirma", "Nomi", "Rasm", "Tavsif", "TugashSana", "YaratilganVaqt" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 20, "Yangi yil chegirmasi", null, "Yangi yil munosabati bilan 20% chegirma", new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4973) },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 25, "Do'stingni olib kel", null, "Do'stingni olib kel, ikkalang ham 25% chegirma oling", new DateTime(2024, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4975) }
                });

            migrationBuilder.InsertData(
                table: "Aloqa",
                columns: new[] { "Id", "Email", "Ism", "Mavzu", "Oqilgan", "Telefon", "Xabar", "YuborilganSana" },
                values: new object[,]
                {
                    { 1, "akmal@mail.uz", "Akmal Jo'rayev", "A'zolik haqida ma'lumot", true, "+998901234500", "Salom, men yangi a'zo bo'lmoqchiman. Tariflaringiz haqida ma'lumot bering.", new DateTime(2025, 12, 20, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4995) },
                    { 2, "dilbar@mail.uz", "Dilbar Xasanova", "Murabbiy maslahati", false, "+998902345600", "Menda orqa mushaklarda og'riq bor. Qaysi murabbiy bilan mashg'ulot o'tishim kerak?", new DateTime(2025, 12, 22, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4999) }
                });

            migrationBuilder.InsertData(
                table: "Murabbiylar",
                columns: new[] { "Id", "Biografiya", "Email", "Familiya", "Faol", "Ism", "Rasm", "Tajriba", "Telefon", "YaratilganVaqt", "Yunalish" },
                values: new object[,]
                {
                    { 1, "Professional gym trener", null, "Rahimov", true, "Aziz", null, 5, "+998901234567", new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4819), "Gym" },
                    { 2, "Sertifikatlangan yoga o'qituvchisi", null, "Aliyeva", true, "Dilnoza", null, 3, "+998907654321", new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4821), "Yoga" },
                    { 3, "Crossfit mutaxassisi", null, "Karimov", true, "Sardor", null, 7, "+998909876543", new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4823), "Crossfit" }
                });

            migrationBuilder.InsertData(
                table: "Tariflar",
                columns: new[] { "Id", "Faol", "Muddat", "Narx", "Nomi", "Qamrovi", "Tavsif", "YaratilganVaqt" },
                values: new object[,]
                {
                    { 1, true, 30, 200000m, "Basic", "Gym,Cardio Zone", "Asosiy paket", new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4664) },
                    { 2, true, 30, 350000m, "Standard", "Gym,Cardio Zone,Yoga", "O'rtacha paket", new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4667) },
                    { 3, true, 30, 500000m, "Premium", "Gym,Cardio Zone,Yoga,Personal Trainer,Crossfit", "To'liq paket", new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4670) }
                });

            migrationBuilder.InsertData(
                table: "Xizmatlar",
                columns: new[] { "Id", "Faol", "Narx", "Nomi", "Rasm", "Tavsif", "YaratilganVaqt" },
                values: new object[,]
                {
                    { 1, true, 200000m, "Gym", null, "Professional jihozlar bilan ta'minlangan zamonaviy gym", new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4789) },
                    { 2, true, 300000m, "Crossfit", null, "Yuqori intensivlikdagi mashg'ulotlar", new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4791) },
                    { 3, true, 150000m, "Yoga", null, "Tana va ruh uyg'unligini ta'minlash", new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4793) },
                    { 4, true, 400000m, "Personal Trainer", null, "Shaxsiy murabbiy xizmati", new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4794) },
                    { 5, true, 180000m, "Cardio Zone", null, "Yurak-qon tomir mashqlari zonasi", new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4796) }
                });

            migrationBuilder.InsertData(
                table: "Azolar",
                columns: new[] { "Id", "AzolikBoshlanganSana", "AzolikTugashSana", "Email", "Familiya", "FaolAzolik", "Ism", "Jins", "Manzil", "Rasm", "TarifId", "Telefon", "TugilganSana", "YaratilganVaqt" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "sanjar@mail.uz", "Aliyev", true, "Sanjar", "Erkak", "Toshkent sh., Yunusobod t.", null, 2, "+998901112233", new DateTime(1990, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4917) },
                    { 2, new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "gulnora@mail.uz", "Raximova", true, "Gulnora", "Ayol", "Toshkent sh., Chilonzor t.", null, 1, "+998902223344", new DateTime(1995, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4920) }
                });

            migrationBuilder.InsertData(
                table: "Mashgulotlar",
                columns: new[] { "Id", "BoshlanishVaqti", "Faol", "HaftaKuni", "HozirgiIshtirokchilar", "MaksimalIshtirokchilar", "MurabbiyId", "Nomi", "Sana", "Tavsif", "TugashVaqti", "YaratilganVaqt" },
                values: new object[,]
                {
                    { 1, new TimeSpan(0, 9, 0, 0, 0), true, "Dushanba", 8, 15, 3, "CrossFit Training", new DateTime(2025, 12, 26, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4872), "Kuch va chidamlilik mashg'uloti", new TimeSpan(0, 10, 0, 0, 0), new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4882) },
                    { 2, new TimeSpan(0, 10, 30, 0, 0), true, "Dushanba", 12, 20, 2, "Yoga Class", new DateTime(2025, 12, 26, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4884), "Tangachalik va tinchlik", new TimeSpan(0, 11, 30, 0, 0), new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4886) }
                });

            migrationBuilder.InsertData(
                table: "AzolikTarixi",
                columns: new[] { "Id", "AzoId", "BoshlanishSana", "Izoh", "TarifId", "TolanganSumma", "TolovSanasi", "TolovTuri", "TugashSana", "YaratilganVaqt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Premium tarif", 2, 500000m, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Karta", new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4945) },
                    { 2, 2, new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Standart tarif", 1, 300000m, new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Naqd", new DateTime(2024, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 25, 9, 39, 37, 951, DateTimeKind.Local).AddTicks(4949) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Azolar_TarifId",
                table: "Azolar",
                column: "TarifId");

            migrationBuilder.CreateIndex(
                name: "IX_AzolikTarixi_AzoId",
                table: "AzolikTarixi",
                column: "AzoId");

            migrationBuilder.CreateIndex(
                name: "IX_AzolikTarixi_TarifId",
                table: "AzolikTarixi",
                column: "TarifId");

            migrationBuilder.CreateIndex(
                name: "IX_Mashgulotlar_MurabbiyId",
                table: "Mashgulotlar",
                column: "MurabbiyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Aksiya");

            migrationBuilder.DropTable(
                name: "Aloqa");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AzolikTarixi");

            migrationBuilder.DropTable(
                name: "Mashgulotlar");

            migrationBuilder.DropTable(
                name: "Xizmatlar");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Azolar");

            migrationBuilder.DropTable(
                name: "Murabbiylar");

            migrationBuilder.DropTable(
                name: "Tariflar");
        }
    }
}
