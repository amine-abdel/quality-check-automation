using BookStore.Models.Repo;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MVC_SONASID.Models;
using MVC_SONASID.Models.Repo;
using Sonacid.Models;
using Sonacid.Models.Rep;
using System;
using System.Linq;

namespace Sonacid
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                });
            services.AddScoped<IMasse_Lineique_Repo<Masse_Lineique_I>, Masse_Lineique_IDbRepo>();
          

            services.AddScoped<IMasse_Lineique_Repo<Masse_Lineique_II>, Masse_Lineique_IIDbRepo>();
           
            services.AddScoped<IMasse_Lineique_Repo<H_V>, H_V_DbRepo>();

            services.AddSingleton<IMasse_Lineique_Repo<FARDEAUX>, FARDEAUXRepo>();

            services.AddSingleton<IMasse_Lineique_Repo<COURONNES>, COURONNESRepo>();
            services.AddDbContext<SonacidDbContext>(options=> 
            {
                options.UseSqlServer(Configuration.GetConnectionString("SqlDb"));
            });
           
            services.AddControllersWithViews(options =>
            {
                var policy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
                options.Filters.Add(new AuthorizeFilter(policy));
            });
            services.AddMvc();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            // Seed default user "kanza" if missing
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<SonacidDbContext>();
                db.Database.Migrate();
                if (!db.Users.Any(u => u.Username == "kanza"))
                {
                    db.Users.Add(new User
                    {
                        Username = "kanza",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Kanza@123"),
                        CreatedAtUtc = DateTime.UtcNow,
                        IsActive = true
                    });
                    db.SaveChanges();
                }
            }

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapControllerRoute(
                    name: "auth",
                    pattern: "{controller=Account}/{action=Login}/{id?}");
            });
        }
    }
}
