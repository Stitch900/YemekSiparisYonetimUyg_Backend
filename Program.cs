using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using YemekSiparisAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace YemekSiparisAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.WebHost.UseUrls("http://0.0.0.0:5147");

            // 1. JWT Ayarlarýný tamamen kaldýrmýyoruz (ihtiyacýn olabilir) ama Swagger'da zorunlu yapmýyoruz.
            var jwtSettings = builder.Configuration.GetSection("Jwt");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Key"] ?? "VarsayilanGeciciKey123");

            builder.Services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"]
                };
            });

            // DbContext kaydý
            builder.Services.AddDbContext<YemekSiparisVtContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // 2. SWAGGER'DAKÝ KÝLÝDÝ KALDIRDIK
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Yemek Sipariþ API", Version = "v1" });
                // Buradaki AddSecurityDefinition ve AddSecurityRequirement kýsýmlarýný tamamen sildik.
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // 3. YETKÝLENDÝRMEYÝ DEVRE DIÞI BIRAKTIK (Middleware)
            // app.UseAuthentication(); // Bu satýrý yorum satýrý yaptýk
             //app.UseAuthorization();  // Bu satýrý yorum satýrý yaptýk

            app.MapControllers();

            app.Run();
        }
    }
}