namespace DataLib.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Accountchange : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.FixedDeposits", "PAN_Number", c => c.String(nullable: false));
            AddColumn("dbo.Loans", "PAN_Number", c => c.String(nullable: false));
            AddColumn("dbo.SavingsAccounts", "PAN_Number", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.SavingsAccounts", "PAN_Number");
            DropColumn("dbo.Loans", "PAN_Number");
            DropColumn("dbo.FixedDeposits", "PAN_Number");
        }
    }
}
