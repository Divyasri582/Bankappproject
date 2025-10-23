namespace DataLib.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SyncWithCurrentModel : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.FixedDeposits", "CustomerId", c => c.String(nullable: false, maxLength: 128));
            CreateIndex("dbo.FixedDeposits", "CustomerId");
            AddForeignKey("dbo.FixedDeposits", "CustomerId", "dbo.Customers", "CustomerId", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.FixedDeposits", "CustomerId", "dbo.Customers");
            DropIndex("dbo.FixedDeposits", new[] { "CustomerId" });
            AlterColumn("dbo.FixedDeposits", "CustomerId", c => c.String());
        }
    }
}
