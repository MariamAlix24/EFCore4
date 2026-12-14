using Microsoft.EntityFrameworkCore;
namespace EFCore4
{
    public class BankDbContext : DbContext
    {
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=localhost\\SQLEXPRESS;Database=EFCore44;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>(entity =>
            {
                entity.HasKey(b => b.Code);
                entity.Property(b => b.Code).HasMaxLength(20);
                entity.Property(b => b.Name).HasMaxLength(100);
                entity.Property(b => b.Address).HasMaxLength(200);
                entity.Property(b => b.PhoneNumber).HasMaxLength(20);
            });
            modelBuilder.Entity<Manager>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.FullName).HasMaxLength(100);
                entity.Property(m => m.Email).HasMaxLength(100);
                entity.Property(m => m.PhoneNumber).HasMaxLength(20);

                entity.HasOne(m => m.Branch)
                      .WithOne(b => b.Manager)
                      .HasForeignKey<Manager>(m => m.BranchCode)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.FullName).HasMaxLength(100);
                entity.Property(c => c.NationalId).HasMaxLength(20);
                entity.Property(c => c.Email).HasMaxLength(100);
                entity.Property(c => c.PhoneNumber).HasMaxLength(20);
                entity.Property(c => c.Address).HasMaxLength(200);
            });
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(a => a.AccountNumber);
                entity.Property(a => a.AccountNumber).HasMaxLength(30);
                entity.Property(a => a.CurrentBalance).HasColumnType("decimal(18,2)");
                entity.HasOne(a => a.Branch)
                      .WithMany(b => b.Accounts)
                      .HasForeignKey(a => a.BranchCode)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<CustomerAccount>(entity =>
            {
                entity.HasKey(ca => new { ca.CustomerId, ca.AccountNumber });
                entity.HasOne(ca => ca.Customer)
                      .WithMany(c => c.CustomerAccounts)
                      .HasForeignKey(ca => ca.CustomerId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(ca => ca.Account)
                      .WithMany(a => a.CustomerAccounts)
                      .HasForeignKey(ca => ca.AccountNumber)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(t => t.TransactionNumber);
                entity.Property(t => t.TransactionNumber).HasMaxLength(40);
                entity.Property(t => t.Amount).HasColumnType("decimal(18,2)");
                entity.Property(t => t.Note).HasMaxLength(300);
                entity.HasOne(t => t.Account)
                      .WithMany(a => a.Transactions)
                      .HasForeignKey(t => t.AccountNumber)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Branch>().HasData(
              new Branch
              {
                  Code = "CAI-01",
                  Name = "Cairo Main Branch",
                  Address = "Tahrir Square, Cairo",
                  PhoneNumber = "0227941000"
              },
              new Branch
              {
                  Code = "ALX-01",
                  Name = "Alexandria Branch",
                  Address = "Corniche Road, Alexandria",
                  PhoneNumber = "035821000"
              }
            );
            modelBuilder.Entity<Manager>().HasData(
            new Manager
            {
                Id = 1,
                FullName = "Hany Mahmoud",
                Email = "hany.mahmoud@bank.com",
                PhoneNumber = "01012345678",
                HireDate = new DateTime(2021, 5, 10),
                BranchCode = "CAI-01"
            },
            new Manager
            {
                Id = 2,
                FullName = "Salma Hassan",
                Email = "salma.hassan@bank.com",
                PhoneNumber = "01298765432",
                HireDate = new DateTime(2022, 3, 15),
                BranchCode = "ALX-01"
            }
            );
        }
    }
}
