using Data.Interfaces.IRepositorio;
using Models.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositorio
{
    public class ClienteRepositorio : Repositorio<Cliente>, IClienteRepositorio
    {
        private readonly ApplicationDbContext _db;

        public ClienteRepositorio(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Actualizar(Cliente cliente)
        {
            var clienteDb = _db.Clientes.FirstOrDefault(c => c.ClienteID == cliente.ClienteID);
            if (clienteDb != null)
            {
                clienteDb.Nombre = cliente.Nombre;
                clienteDb.Celular = cliente.Celular;
                clienteDb.Direccion = cliente.Direccion;
                _db.SaveChanges();
            }
        }
    }
}
