using Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;


namespace API.Middleware
{
    public class ValidarSesionMiddleware
    {
        private readonly RequestDelegate _next;

        public ValidarSesionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ApplicationDbContext db)
        {
            // Solo validar si el endpoint requiere autorización
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var token = context.Request.Headers["Authorization"]
                    .FirstOrDefault()?.Replace("Bearer ", "");

                if (!string.IsNullOrEmpty(token))
                {
                    var sesion = await db.Sesiones
                        .FirstOrDefaultAsync(s => s.Token == token && s.Activa);

                    if (sesion == null || sesion.FechaExpiracion < DateTime.Now)
                    {
                        if (sesion != null)
                        {
                            sesion.Activa = false;
                            await db.SaveChangesAsync();
                        }

                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsync("Sesión expirada. Por favor inicia sesión nuevamente.");
                        return;
                    }
                }
            }

            await _next(context);
        }
    }
}
