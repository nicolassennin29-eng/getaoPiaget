using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using getaoWeb.Models;

namespace getaoWeb.Data
{
    public class getaoWebContext : DbContext
    {
        public getaoWebContext (DbContextOptions<getaoWebContext> options)
            : base(options)
        {
        }

        public DbSet<getaoWeb.Models.Aluno> Aluno { get; set; } = default!;
    }
}
