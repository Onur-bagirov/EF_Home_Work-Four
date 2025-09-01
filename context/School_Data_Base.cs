using EF_Home_Work_Four.Entities;
using Microsoft.EntityFrameworkCore;
namespace EF_Home_Work_Four.context
{
    internal class School_Data_Base :DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=WINDOWS_11_ONUR\\MSSQLSERVER01;Initial Catalog=School_DB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
            base.OnConfiguring(optionsBuilder);
        }
        DbSet<Authors> Authors { get; set; }
        DbSet<Themes> Themes { get; set; }
        DbSet<Books> Books { get; set; }
        DbSet<Press> Press { get; set; }
        DbSet<Teachers> Teachers { get; set; }
        DbSet<T_Cards> T_Cards { get; set; }
        DbSet<S_Cards> S_Cards { get; set; }
        DbSet<Categories> Categories { get; set; }
        DbSet<Departments> Departments { get; set; }
        DbSet<Libs> Libs { get; set; }
        DbSet<Students> Students { get; set; }
        DbSet<Groups> Groups { get; set; }
    }
}
