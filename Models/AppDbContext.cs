using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

namespace FitnessZal.Models
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<Tariflar> Tariflar { get; set; }
        public DbSet<Xizmatlar> Xizmatlar { get; set; }
        public DbSet<Murabbiylar> Murabbiylar { get; set; }
        public DbSet<Mashgulotlar> Mashgulotlar { get; set; }
        public DbSet<Azolar> Azolar { get; set; }
        public DbSet<AzolikTarixi> AzolikTarixi { get; set; }
        public DbSet<Aksiya> Aksiya { get; set; }
        public DbSet<Aloqa> Aloqa { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Muhim: Avval barcha munosabatlarni konfiguratsiya qilish
            // CASCADE DELETE muammosini hal qilish

            // 1. Azolar -> Tariflar
            modelBuilder.Entity<Azolar>()
                .HasOne(a => a.Tarif)
                .WithMany(t => t.Azolar)
                .HasForeignKey(a => a.TarifId)
                .OnDelete(DeleteBehavior.Restrict); // CASCADE emas!

            // 2. AzolikTarixi -> Tariflar
            modelBuilder.Entity<AzolikTarixi>()
                .HasOne(at => at.Tarif)
                .WithMany()
                .HasForeignKey(at => at.TarifId)
                .OnDelete(DeleteBehavior.Restrict); // CASCADE emas!

            // 3. AzolikTarixi -> Azolar
            modelBuilder.Entity<AzolikTarixi>()
                .HasOne(at => at.Azo)
                .WithMany(a => a.AzolikTarixi)
                .HasForeignKey(at => at.AzoId)
                .OnDelete(DeleteBehavior.Cascade);

            // 4. Mashgulotlar -> Murabbiylar
            modelBuilder.Entity<Mashgulotlar>()
                .HasOne(m => m.Murabbiy)
                .WithMany(mr => mr.Mashgulotlar)
                .HasForeignKey(m => m.MurabbiyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Endi DEMO MA'LUMOTLAR
            // (oldingi kabi demo ma'lumotlar, lekin YaratilganVaqt = aniq sana bilan)

            // 1. Tariflar
            modelBuilder.Entity<Tariflar>().HasData(
                new Tariflar { Id = 1, Nomi = "Basic", Narx = 200000, Muddat = 30, Tavsif = "Asosiy paket", Qamrovi = "Gym,Cardio Zone", Faol = true, YaratilganVaqt = DateTime.Now },
                new Tariflar { Id = 2, Nomi = "Standard", Narx = 350000, Muddat = 30, Tavsif = "O'rtacha paket", Qamrovi = "Gym,Cardio Zone,Yoga", Faol = true, YaratilganVaqt = DateTime.Now },
                new Tariflar { Id = 3, Nomi = "Premium", Narx = 500000, Muddat = 30, Tavsif = "To'liq paket", Qamrovi = "Gym,Cardio Zone,Yoga,Personal Trainer,Crossfit", Faol = true, YaratilganVaqt = DateTime.Now }
            );

            // 2. Xizmatlar
            modelBuilder.Entity<Xizmatlar>().HasData(
                new Xizmatlar { Id = 1, Nomi = "Gym", Tavsif = "Professional jihozlar bilan ta'minlangan zamonaviy gym", Narx = 200000, Faol = true, YaratilganVaqt = DateTime.Now },
                new Xizmatlar { Id = 2, Nomi = "Crossfit", Tavsif = "Yuqori intensivlikdagi mashg'ulotlar", Narx = 300000, Faol = true, YaratilganVaqt = DateTime.Now },
                new Xizmatlar { Id = 3, Nomi = "Yoga", Tavsif = "Tana va ruh uyg'unligini ta'minlash", Narx = 150000, Faol = true, YaratilganVaqt = DateTime.Now },
                new Xizmatlar { Id = 4, Nomi = "Personal Trainer", Tavsif = "Shaxsiy murabbiy xizmati", Narx = 400000, Faol = true, YaratilganVaqt = DateTime.Now },
                new Xizmatlar { Id = 5, Nomi = "Cardio Zone", Tavsif = "Yurak-qon tomir mashqlari zonasi", Narx = 180000, Faol = true, YaratilganVaqt = DateTime.Now }
            );

            // 3. Murabbiylar
            modelBuilder.Entity<Murabbiylar>().HasData(
                new Murabbiylar { Id = 1, Ism = "Aziz", Familiya = "Rahimov", Yunalish = "Gym", Tajriba = 5, Telefon = "+998901234567", Biografiya = "Professional gym trener", Faol = true, YaratilganVaqt = DateTime.Now },
                new Murabbiylar { Id = 2, Ism = "Dilnoza", Familiya = "Aliyeva", Yunalish = "Yoga", Tajriba = 3, Telefon = "+998907654321", Biografiya = "Sertifikatlangan yoga o'qituvchisi", Faol = true, YaratilganVaqt = DateTime.Now },
                new Murabbiylar { Id = 3, Ism = "Sardor", Familiya = "Karimov", Yunalish = "Crossfit", Tajriba = 7, Telefon = "+998909876543", Biografiya = "Crossfit mutaxassisi", Faol = true, YaratilganVaqt = DateTime.Now }
            );

            // 4. Mashgulotlar (demo)
            modelBuilder.Entity<Mashgulotlar>().HasData(
                new Mashgulotlar
                {
                    Id = 1,
                    Nomi = "CrossFit Training",
                    Sana = DateTime.Now.AddDays(1),
                    BoshlanishVaqti = new TimeSpan(9, 0, 0),
                    TugashVaqti = new TimeSpan(10, 0, 0),
                    Tavsif = "Kuch va chidamlilik mashg'uloti",
                    MaksimalIshtirokchilar = 15,
                    HozirgiIshtirokchilar = 8,
                    MurabbiyId = 3,
                    Faol = true,
                    YaratilganVaqt = DateTime.Now,
                    HaftaKuni = "Dushanba"
                },
                new Mashgulotlar
                {
                    Id = 2,
                    Nomi = "Yoga Class",
                    Sana = DateTime.Now.AddDays(1),
                    BoshlanishVaqti = new TimeSpan(10, 30, 0),
                    TugashVaqti = new TimeSpan(11, 30, 0),
                    Tavsif = "Tangachalik va tinchlik",
                    MaksimalIshtirokchilar = 20,
                    HozirgiIshtirokchilar = 12,
                    MurabbiyId = 2,
                    Faol = true,
                    YaratilganVaqt = DateTime.Now,
                    HaftaKuni = "Dushanba"
                }
            );

            // 5. Azolar (demo)
            modelBuilder.Entity<Azolar>().HasData(
                new Azolar
                {
                    Id = 1,
                    Ism = "Sanjar",
                    Familiya = "Aliyev",
                    Telefon = "+998901112233",
                    Email = "sanjar@mail.uz",
                    TugilganSana = new DateTime(1990, 5, 15),
                    Jins = "Erkak",
                    Manzil = "Toshkent sh., Yunusobod t.",
                    AzolikBoshlanganSana = new DateTime(2024, 1, 10),
                    AzolikTugashSana = new DateTime(2024, 12, 10),
                    FaolAzolik = true,
                    TarifId = 2,
                    YaratilganVaqt = DateTime.Now
                },
                new Azolar
                {
                    Id = 2,
                    Ism = "Gulnora",
                    Familiya = "Raximova",
                    Telefon = "+998902223344",
                    Email = "gulnora@mail.uz",
                    TugilganSana = new DateTime(1995, 8, 22),
                    Jins = "Ayol",
                    Manzil = "Toshkent sh., Chilonzor t.",
                    AzolikBoshlanganSana = new DateTime(2024, 2, 15),
                    AzolikTugashSana = new DateTime(2024, 11, 15),
                    FaolAzolik = true,
                    TarifId = 1,
                    YaratilganVaqt = DateTime.Now
                }
            );

            // 6. AzolikTarixi (demo)
            modelBuilder.Entity<AzolikTarixi>().HasData(
                new AzolikTarixi
                {
                    Id = 1,
                    AzoId = 1,
                    TarifId = 2,
                    TolanganSumma = 500000,
                    TolovSanasi = new DateTime(2024, 1, 10),
                    BoshlanishSana = new DateTime(2024, 1, 10),
                    TugashSana = new DateTime(2024, 2, 10),
                    TolovTuri = "Karta",
                    Izoh = "Premium tarif",
                    YaratilganVaqt = DateTime.Now
                },
                new AzolikTarixi
                {
                    Id = 2,
                    AzoId = 2,
                    TarifId = 1,
                    TolanganSumma = 300000,
                    TolovSanasi = new DateTime(2024, 2, 15),
                    BoshlanishSana = new DateTime(2024, 2, 15),
                    TugashSana = new DateTime(2024, 3, 15),
                    TolovTuri = "Naqd",
                    Izoh = "Standart tarif",
                    YaratilganVaqt = DateTime.Now
                }
            );

            // 7. Aksiya (demo)
            modelBuilder.Entity<Aksiya>().HasData(
                new Aksiya
                {
                    Id = 1,
                    Nomi = "Yangi yil chegirmasi",
                    Tavsif = "Yangi yil munosabati bilan 20% chegirma",
                    FoizChegirma = 20,
                    BoshlanishSana = new DateTime(2024, 12, 1),
                    TugashSana = new DateTime(2024, 12, 31),
                    Faol = true,
                    YaratilganVaqt = DateTime.Now
                },
                new Aksiya
                {
                    Id = 2,
                    Nomi = "Do'stingni olib kel",
                    Tavsif = "Do'stingni olib kel, ikkalang ham 25% chegirma oling",
                    FoizChegirma = 25,
                    BoshlanishSana = new DateTime(2024, 1, 1),
                    TugashSana = new DateTime(2024, 12, 31),
                    Faol = true,
                    YaratilganVaqt = DateTime.Now
                }
            );

            // 8. Aloqa (demo)
            modelBuilder.Entity<Aloqa>().HasData(
                new Aloqa
                {
                    Id = 1,
                    Ism = "Akmal Jo'rayev",
                    Email = "akmal@mail.uz",
                    Telefon = "+998901234500",
                    Mavzu = "A'zolik haqida ma'lumot",
                    Xabar = "Salom, men yangi a'zo bo'lmoqchiman. Tariflaringiz haqida ma'lumot bering.",
                    Oqilgan = true,
                    YuborilganSana = DateTime.Now.AddDays(-5)
                },
                new Aloqa
                {
                    Id = 2,
                    Ism = "Dilbar Xasanova",
                    Email = "dilbar@mail.uz",
                    Telefon = "+998902345600",
                    Mavzu = "Murabbiy maslahati",
                    Xabar = "Menda orqa mushaklarda og'riq bor. Qaysi murabbiy bilan mashg'ulot o'tishim kerak?",
                    Oqilgan = false,
                    YuborilganSana = DateTime.Now.AddDays(-3)
                }
            );

            // Decimal precision
            modelBuilder.Entity<Tariflar>()
                .Property(t => t.Narx)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Xizmatlar>()
                .Property(x => x.Narx)
                .HasPrecision(18, 2);

            modelBuilder.Entity<AzolikTarixi>()
                .Property(a => a.TolanganSumma)
                .HasPrecision(18, 2);
        }
    }
}