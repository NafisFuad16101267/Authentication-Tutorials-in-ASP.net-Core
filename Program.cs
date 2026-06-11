using FirstCoreMVCWebApplication.Model;
using Microsoft.Extensions.Options;

namespace FirstCoreMVCWebApplication
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add MVC Services to the container.
            // This service provides controllers, views, tempdata, viewbag, viewdata etc.
            builder.Services.AddMvc(options => 
            {
                options.Filters.Add(new CustomAuthorizationFilterAttribute());
            });

            builder.Services.AddAuthentication(Options =>
            {
                Options.DefaultScheme = "MyCookieAuth";
            }).AddCookie("MyCookieAuth", Options => 
            {
                Options.Cookie.Name = "ZZTLUserSessionCookie";
                Options.LoginPath = "/Account/Login";
            });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            // Enable routing middleware, which matches incoming HTTP requests to endpoints defined in the application
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            // Map the default controller route (convention: {controller=Home}/{action=Index}/{id?})
            // This means if no specific route is provided, it will default to HomeController and Index action
            // app.MapDefaultControllerRoute();

            app.MapControllerRoute(
                name: "default", // Name of the route
                pattern: "{controller=Account}/{action=Login}/{id?}" // URL pattern for the route
            );

            app.Run();
        }
    }
}
