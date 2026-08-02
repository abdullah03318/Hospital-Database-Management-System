using Project_Hospital;
using System.Data.Entity;
using YourNamespace.Models;

public class HospitalContext : DbContext
{
    public HospitalContext() : base("name=HospitalConnectionString") { }

    public DbSet<Physician> Physicians { get; set; }
 
}
