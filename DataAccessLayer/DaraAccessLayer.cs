using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;
using System.Data.Entity;

namespace DataAccessLayer
{
    

    public class JerboaContext : DbContext
    {
        public JerboaContext() : base("name=JerboaConnection")
        {
            Database.SetInitializer<JerboaContext>(new JerboaInitializer());
        }
        public DbSet<Jerboa> Jerboas { get; set; }
        public DbSet<JerboaColor> Colors { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Jerboa>()
                .HasRequired(j => j.Color)
                .WithMany(c => c.Jerboas)
                .HasForeignKey(j => j.JerboaColorId);

            base.OnModelCreating(modelBuilder);
        }

        public class JerboaInitializer : CreateDatabaseIfNotExists<JerboaContext>
        {
            protected override void Seed(JerboaContext context)
            {
                var colors = new List<JerboaColor>()
                {
                    new JerboaColor {Name = "белый"},
                    new JerboaColor {Name = "черный"},
                    new JerboaColor {Name = "песчаный"},
                    new JerboaColor {Name = "серый"},
                    new JerboaColor {Name = "рыжий"}
                };

                context.Colors.AddRange(colors);
                context.SaveChanges();
                base.Seed(context);
            }
        }
    }
}
