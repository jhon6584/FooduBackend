using Data;
using Data.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models.DTOs;
using Models.Entidades;
using System.Security.Cryptography;
using System.Text;

namespace API.Controllers
{

    public class UsuarioController : BaseApiController
    {
        private readonly ApplicationDbContext _db;
        private readonly ITokenServicio _tokenServicio;

        public UsuarioController(ApplicationDbContext db, ITokenServicio tokenServicio)
        {
            _db = db;
            _tokenServicio = tokenServicio;
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            var usuarios = await _db.Usuarios.ToListAsync();
            return Ok(usuarios);

        }
        [Authorize]
        [HttpGet ("{id}")]
        public ActionResult<Usuario> GetUsuarios(int id) { 
            var usuario = _db.Usuarios.FindAsync(id);
            return Ok(usuario);
        }
        [HttpPost("registro")]
        public async Task<ActionResult<UsuarioDto>> Registro(RegistroDto registroDto)
        {
            if (await UsuarioExiste(registroDto.Usuario))
            { 
                return BadRequest("El nombre de usuario ya existe"); 
            }

            using var hmac = new HMACSHA512();
            var usuario = new Usuario
            {
                NombreNegocio = registroDto.NombreNegocio,
                NombreUsuario = registroDto.Usuario.ToLower(),
                Email = registroDto.Email,
                Telefono = registroDto.Telefono,
                ContrasenaHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(registroDto.Contrasena)),
                ContrasenaSalt = hmac.Key,
                FechaRegistro = DateTime.Now,
                Activo = true
            };
            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync();
            return new UsuarioDto
            {
                Usuario = usuario.NombreUsuario,
                Token = _tokenServicio.GenerarToken(usuario)
            };

        }

        [HttpPost("login")]
        public async Task<ActionResult<UsuarioDto>> Login(LoginDto loginDto)
        {
            var usuario = await _db.Usuarios
                .SingleOrDefaultAsync(x => x.NombreUsuario == loginDto.Usuario.ToLower());
            if (usuario == null)
            {
                return Unauthorized("Usuario no encontrado");
            }
            using var hmac = new HMACSHA512(usuario.ContrasenaSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Contrasena));
            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != usuario.ContrasenaHash[i])
                {
                    return Unauthorized("Contraseña incorrecta");
                }
            }

            // 🔐 Generar token
            var token = _tokenServicio.GenerarToken(usuario);

            // 💾 Guardar sesión en base de datos
            var sesion = new Sesion
            {
                UsuarioId = usuario.Id,
                Token = token,
                FechaInicio = DateTime.Now,
                FechaExpiracion = DateTime.Now.AddMinutes(20), 
                Activa = true
            };

            _db.Sesiones.Add(sesion);
            await _db.SaveChangesAsync();


            return new UsuarioDto { Usuario = usuario.NombreUsuario, Token = _tokenServicio.GenerarToken(usuario) };
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(string token)
        {
            var sesion = await _db.Sesiones.SingleOrDefaultAsync(x => x.Token == token && x.Activa);
            if (sesion == null)
                return NotFound("Sesión no encontrada");

            sesion.Activa = false;
            await _db.SaveChangesAsync();

            return Ok("Sesión cerrada correctamente");
        }


        private async Task<bool> UsuarioExiste(string usuario)
        {
            return await _db.Usuarios.AnyAsync(x => x.NombreUsuario == usuario.ToLower());
        }



    }
}
