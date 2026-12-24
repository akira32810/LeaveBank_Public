namespace LeaveSell.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.LeaveBankModels",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        EmployeeID = c.String(nullable: false),
                        LastName = c.String(nullable: false),
                        FirstName = c.String(nullable: false),
                        UserEmail = c.String(nullable: false),
                        Department = c.String(nullable: false),
                        Title = c.String(nullable: false),
                        ContactPhone = c.String(nullable: false),
                        NumOfHoursToDonate = c.Int(nullable: false),
                        ConsentElection = c.Boolean(nullable: false),
                        DateSubmitted = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.LeaveBankModels");
        }
    }
}
