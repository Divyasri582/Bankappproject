namespace DataLib.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCustomerIdToSavingsAccount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.FDTransactions", "CustomerId", c => c.String());
            AddColumn("dbo.LoanTransactions", "CustomerId", c => c.String());
            AddColumn("dbo.SavingsAccounts", "CustomerId", c => c.String());
            AddColumn("dbo.SavingsTransactions", "CustomerId", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.SavingsTransactions", "CustomerId");
            DropColumn("dbo.SavingsAccounts", "CustomerId");
            DropColumn("dbo.LoanTransactions", "CustomerId");
            DropColumn("dbo.FDTransactions", "CustomerId");
        }
    }
}
