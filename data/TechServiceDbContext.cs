using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using TechService.data.models;

namespace TechService.data
{
    public class TechServiceDbContext : DbContext
    {
        public TechServiceDbContext()
        {

        }
        public TechServiceDbContext(DbContextOptions<TechServiceDbContext> options)
        {

        }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Device> Devices { get; set; }

        public DbSet<RepairOrder> RepairOrders { get; set; }

        public DbSet<RepairTask> RepairTasks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=AB_LAPTOP\\SQLEXPRESS;Database=ServiceDb;Trusted_Connection=True;Encrypt=False;");
            }

        }
    }
}
