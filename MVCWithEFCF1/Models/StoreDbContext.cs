using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;


namespace MVCWithEFCF1.Models
{
    public class StoreDbContext:DbContext
    {
        public StoreDbContext():base("StoreDbContext")
        {
            
        }
        public DbSet<Category> categories { get; set; }
        public DbSet<Product> products { get; set; }
    }
}