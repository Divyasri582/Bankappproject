using DataLib.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Context
{
    public class BankAppDbContext : DbContext
    {
        public BankAppDbContext() : base("name=BankAppDbConnection")
        {
        }

        // DbSets
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<FixedDeposit> FixedDeposits { get; set; }
        public DbSet<FDTransaction> FDTransactions { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<LoanTransaction> LoanTransactions { get; set; }
        public DbSet<SavingsAccount> SavingsAccounts { get; set; }
        public DbSet<SavingsTransaction> SavingsTransactions { get; set; }
        public DbSet<Login> Login { get; set; }

        // Optional: Fluent API configurations
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // You can add relationships and constraints here if needed
            base.OnModelCreating(modelBuilder);
        }
    }
}
