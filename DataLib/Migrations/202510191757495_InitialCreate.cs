namespace DataLib.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Accounts",
                c => new
                    {
                        AccountId = c.String(nullable: false, maxLength: 128),
                        CustomerId = c.String(),
                        AccountType = c.String(),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.AccountId);
            
            CreateTable(
                "dbo.Customers",
                c => new
                    {
                        CustomerId = c.String(nullable: false, maxLength: 128),
                        CustomerName = c.String(),
                        PAN_Number = c.String(),
                        DOB = c.DateTime(nullable: false),
                        Address = c.String(),
                        Email = c.String(),
                        Phone = c.String(),
                    })
                .PrimaryKey(t => t.CustomerId);
            
            CreateTable(
                "dbo.Departments",
                c => new
                    {
                        DepartmentId = c.String(nullable: false, maxLength: 128),
                        DepartmentName = c.String(),
                    })
                .PrimaryKey(t => t.DepartmentId);
            
            CreateTable(
                "dbo.Employees",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EmployeeId = c.String(),
                        EmployeeName = c.String(),
                        DepartmentId = c.String(),
                        PAN_Number = c.String(),
                        Email = c.String(),
                        Phone = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.FDTransactions",
                c => new
                    {
                        FDTransactionId = c.Int(nullable: false, identity: true),
                        FDAccountId = c.String(),
                        TransactionDate = c.DateTime(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TransactionType = c.String(),
                    })
                .PrimaryKey(t => t.FDTransactionId);
            
            CreateTable(
                "dbo.FixedDeposits",
                c => new
                    {
                        FDAccountId = c.String(nullable: false, maxLength: 128),
                        CustomerId = c.String(),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        FD_ROI = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.FDAccountId);
            
            CreateTable(
                "dbo.Loans",
                c => new
                    {
                        LoanAccountId = c.String(nullable: false, maxLength: 128),
                        CustomerId = c.String(),
                        LoanAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        InterestRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.LoanAccountId);
            
            CreateTable(
                "dbo.LoanTransactions",
                c => new
                    {
                        LoanTransactionId = c.Int(nullable: false, identity: true),
                        LoanAccountId = c.String(),
                        TransactionDate = c.DateTime(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TransactionType = c.String(),
                    })
                .PrimaryKey(t => t.LoanTransactionId);
            
            CreateTable(
                "dbo.Logins",
                c => new
                    {
                        LoginID = c.Int(nullable: false, identity: true),
                        UserID = c.String(),
                        UserRole = c.String(),
                        Password = c.String(),
                    })
                .PrimaryKey(t => t.LoginID);
            
            CreateTable(
                "dbo.SavingsAccounts",
                c => new
                    {
                        AccountId = c.String(nullable: false, maxLength: 128),
                        Balance = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.AccountId);
            
            CreateTable(
                "dbo.SavingsTransactions",
                c => new
                    {
                        TransactionId = c.Int(nullable: false, identity: true),
                        AccountId = c.String(),
                        TransactionDate = c.DateTime(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TransactionType = c.String(),
                    })
                .PrimaryKey(t => t.TransactionId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.SavingsTransactions");
            DropTable("dbo.SavingsAccounts");
            DropTable("dbo.Logins");
            DropTable("dbo.LoanTransactions");
            DropTable("dbo.Loans");
            DropTable("dbo.FixedDeposits");
            DropTable("dbo.FDTransactions");
            DropTable("dbo.Employees");
            DropTable("dbo.Departments");
            DropTable("dbo.Customers");
            DropTable("dbo.Accounts");
        }
    }
}
