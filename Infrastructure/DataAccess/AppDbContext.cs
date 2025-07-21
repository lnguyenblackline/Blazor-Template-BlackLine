using Application.Extensions.Identity;
using Domain.Entities.ActivityTracker;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DataAccess
{
    public class AppDbContext(DbContextOptions<AppDbContext> option) :
            IdentityDbContext<ApplicationUser>(option)
    {
        public DbSet<Tracker> ActivityTracker { get; set; }
    }
   
}
