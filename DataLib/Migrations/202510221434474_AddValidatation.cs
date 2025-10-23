
    namespace DataLib.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddValidatation : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Accounts", "CustomerId", c => c.String(nullable: false));
            AlterColumn("dbo.Accounts", "AccountType", c => c.String(nullable: false));
            AlterColumn("dbo.Accounts", "Status", c => c.String(nullable: false));
            AlterColumn("dbo.Customers", "CustomerName", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Customers", "PAN_Number", c => c.String(nullable: false));
            AlterColumn("dbo.Customers", "Address", c => c.String(nullable: false, maxLength: 150));
            AlterColumn("dbo.Customers", "Email", c => c.String(nullable: false));
            AlterColumn("dbo.Customers", "Phone", c => c.String(nullable: false));
            AlterColumn("dbo.Employees", "EmployeeId", c => c.String(nullable: false));
            AlterColumn("dbo.Employees", "EmployeeName", c => c.String(nullable: false));
            AlterColumn("dbo.Employees", "DepartmentId", c => c.String(nullable: false));
            AlterColumn("dbo.Employees", "PAN_Number", c => c.String(nullable: false));
            AlterColumn("dbo.Employees", "Email", c => c.String(nullable: false));
            AlterColumn("dbo.Employees", "Phone", c => c.String(nullable: false));
            AlterColumn("dbo.FDTransactions", "FDAccountId", c => c.String(nullable: false));
            AlterColumn("dbo.FDTransactions", "TransactionType", c => c.String(nullable: false));
            AlterColumn("dbo.FDTransactions", "CustomerId", c => c.String(nullable: false));
            AlterColumn("dbo.Loans", "CustomerId", c => c.String(nullable: false));
            AlterColumn("dbo.LoanTransactions", "LoanAccountId", c => c.String(nullable: false));
            AlterColumn("dbo.LoanTransactions", "TransactionType", c => c.String(nullable: false));
            AlterColumn("dbo.LoanTransactions", "CustomerId", c => c.String(nullable: false));
            AlterColumn("dbo.Logins", "UserID", c => c.String(nullable: false));
            AlterColumn("dbo.Logins", "UserRole", c => c.String(nullable: false));
            AlterColumn("dbo.Logins", "Password", c => c.String(nullable: false, maxLength: 20));
            AlterColumn("dbo.SavingsAccounts", "CustomerId", c => c.String(nullable: false));
            AlterColumn("dbo.SavingsTransactions", "AccountId", c => c.String(nullable: false));
            AlterColumn("dbo.SavingsTransactions", "TransactionType", c => c.String(nullable: false));
            AlterColumn("dbo.SavingsTransactions", "CustomerId", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.SavingsTransactions", "CustomerId", c => c.String());
            AlterColumn("dbo.SavingsTransactions", "TransactionType", c => c.String());
            AlterColumn("dbo.SavingsTransactions", "AccountId", c => c.String());
            AlterColumn("dbo.SavingsAccounts", "CustomerId", c => c.String());
            AlterColumn("dbo.Logins", "Password", c => c.String());
            AlterColumn("dbo.Logins", "UserRole", c => c.String());
            AlterColumn("dbo.Logins", "UserID", c => c.String());
            AlterColumn("dbo.LoanTransactions", "CustomerId", c => c.String());
            AlterColumn("dbo.LoanTransactions", "TransactionType", c => c.String());
            AlterColumn("dbo.LoanTransactions", "LoanAccountId", c => c.String());
            AlterColumn("dbo.Loans", "CustomerId", c => c.String());
            AlterColumn("dbo.FDTransactions", "CustomerId", c => c.String());
            AlterColumn("dbo.FDTransactions", "TransactionType", c => c.String());
            AlterColumn("dbo.FDTransactions", "FDAccountId", c => c.String());
            AlterColumn("dbo.Employees", "Phone", c => c.String());
            AlterColumn("dbo.Employees", "Email", c => c.String());
            AlterColumn("dbo.Employees", "PAN_Number", c => c.String());
            AlterColumn("dbo.Employees", "DepartmentId", c => c.String());
            AlterColumn("dbo.Employees", "EmployeeName", c => c.String());
            AlterColumn("dbo.Employees", "EmployeeId", c => c.String());
            AlterColumn("dbo.Customers", "Phone", c => c.String());
            AlterColumn("dbo.Customers", "Email", c => c.String());
            AlterColumn("dbo.Customers", "Address", c => c.String());
            AlterColumn("dbo.Customers", "PAN_Number", c => c.String());
            AlterColumn("dbo.Customers", "CustomerName", c => c.String());
            AlterColumn("dbo.Accounts", "Status", c => c.String());
            AlterColumn("dbo.Accounts", "AccountType", c => c.String());
            AlterColumn("dbo.Accounts", "CustomerId", c => c.String());
        }
    }
}
