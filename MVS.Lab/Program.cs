using Microsoft.EntityFrameworkCore;
using MVS.Lab.DAL;

namespace MVS.Lab
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
            });

            



            var app = builder.Build();

            app.UseStaticFiles();
            app.MapControllerRoute(

                "default",
                "{controller=home}/{action=index}/{id?}"

                );

            app.Run();
        }
    }
}
