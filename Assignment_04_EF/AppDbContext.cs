using Assignment_04_EF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_04_EF
{
    public class AppDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.;database=BankSystem;trusted_Connection=true;trustServerCertificate=true");
        }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<AccountCustomer> AccountCustomers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>().HasKey(b => b.Code);
            modelBuilder.Entity<Account>().HasKey(a => a.AccountNumber);
            modelBuilder.Entity<Transaction>().HasKey(t => t.TransactionNumber);
            modelBuilder.Entity<AccountCustomer>().HasKey(ac => new
            {
                ac.CustomerId,
                ac.AccountNumber
            });
            // branch , manger (1:1)
            modelBuilder.Entity<Branch>().HasOne(b => b.Manager)
                .WithOne(m => m.Branch).HasForeignKey<Branch>(b => b.ManagerId);

            // branch , account (1: M)
            modelBuilder.Entity<Account>().HasOne(a => a.Branch)
                .WithMany(b => b.Accounts).HasForeignKey(a => a.BranchCode);
        
            //Account , transactions (1:M)
            modelBuilder.Entity<Transaction>().HasOne(t => t.Account)
                .WithMany(a => a.Transactions).HasForeignKey(t => t.AccountNumber);

            //Customer , Account (M:M)
            modelBuilder.Entity<AccountCustomer>().HasOne(ac => ac.Customer)
                .WithMany(c => c.AccountCustomers).HasForeignKey(ac => ac.CustomerId);

            modelBuilder.Entity<AccountCustomer>().HasOne(ac => ac.Account)
                .WithMany(a => a.AccountCustomers).HasForeignKey(ac => ac.AccountNumber);
            
            
            modelBuilder.Entity<Account>().Property(a => a.CurrentBalance).HasPrecision(18, 2);
            modelBuilder.Entity<Transaction>().Property(t => t.Amount).HasPrecision(18, 2);


            modelBuilder.Entity<Branch>().HasData(
            new Branch
           {
               Code = "B001",
               Name = "Cairo Branch",
               Address = "Cairo, Egypt",
               PhoneNumber = "02222222",
               ManagerId = 1
           });

            modelBuilder.Entity<Manager>().HasData(
               new Manager
               {
                   Id = 1,
                   FullName = "Ahmed Ahmed",
                   Email = "ahmed@gmail.com",
                   PhoneNumber = "0100000000",
                   HireDate = new DateTime(2020, 1, 1)
               });

            modelBuilder.Entity<Customer>().HasData(
            new Customer
            {
                Id = 1,
                FullName = "Ola Haggag",
                DateOfBirth = new DateTime(2000, 5, 10),
                NationalId = "123456789",
                Email = "ola@gmail.com",
                PhoneNumber = "0111111111",
                Address = "Cairo",
                CustomerType = "Individual"
            });

            modelBuilder.Entity<Account>().HasData(
                new Account
                {
                    AccountNumber = "ACC1001",
                    AccountType = "Savings",
                    OpeningDate = new DateTime(2024, 1, 1),
                    CurrentBalance = 5000,
                    BranchCode = "B001"
                });
            modelBuilder.Entity<Transaction>().HasData(
                new Transaction
                {
                    TransactionNumber = 1,
                    TransactionDate = new DateTime(2026, 1, 5),
                    Amount = 1000,
                    TransactionType = "Deposit",
                    Note = "Initial Deposit",
                    AccountNumber = "ACC1001"
                });
            modelBuilder.Entity<AccountCustomer>().HasData(
                new
                {
                    CustomerId = 1,
                    AccountNumber = "ACC1001",
                    OwnershipStartDate = new DateTime(2024, 1, 1),
                    OwnershipType = "Primary Holder",
                    AccountStatus = "Active"
                });

        }
    }
}
