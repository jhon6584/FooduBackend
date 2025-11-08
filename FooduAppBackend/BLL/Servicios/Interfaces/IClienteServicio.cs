using Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Servicios.Interfaces
{
    public interface IClienteServicio
    {
        Task<IEnumerable<ClienteDto>> ObtenerTodos();
        Task<ClienteDto> Agregar(ClienteDto modeloDto);
        Task Actualizar(ClienteDto modeloDto);
        Task Remover(int id);
        //Task<ClienteDto?> BuscarPorCelular(string celular);



    }
}
