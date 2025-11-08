using AutoMapper;
using BLL.Servicios.Interfaces;
using Data.Interfaces.IRepositorio;
using Microsoft.EntityFrameworkCore;
using Models.DTOs;
using Models.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Servicios
{
    public class ClienteServicio : IClienteServicio
    {
        private readonly IUnidadTrabajo _unidadTrabajo;
        private readonly IMapper _mapper;

        public ClienteServicio(IUnidadTrabajo unidadTrabajo, IMapper mapper)
        {
            _unidadTrabajo = unidadTrabajo;
            _mapper = mapper;
        }

        public async Task<ClienteDto> Agregar(ClienteDto modeloDto)
        {
            try
            {
                Cliente cliente = new Cliente
                {
                    Nombre = modeloDto.Nombre,
                    Celular = modeloDto.Celular,
                    Direccion = modeloDto.Direccion,
                    FechaRegistro = DateTime.Now
                };
                await _unidadTrabajo.Cliente.Agregar(cliente);
                await _unidadTrabajo.Guardar();
                if (cliente.ClienteID == 0)
                    throw new TaskCanceledException("No se pudo guardar el cliente.");
                return _mapper.Map<ClienteDto>(cliente);

            }
            catch (Exception)
            {

                throw;
            }
        }
        public async Task Actualizar(ClienteDto modeloDto)
        {
            try {
                var clienteDb = await _unidadTrabajo.Cliente.ObtenerPrimero(c => c.ClienteID == modeloDto.ClienteID);
                if (clienteDb == null)
                    throw new TaskCanceledException("El cliente no existe.");
                clienteDb.Nombre = modeloDto.Nombre;
                clienteDb.Celular = modeloDto.Celular;
                clienteDb.Direccion = modeloDto.Direccion;
                _unidadTrabajo.Cliente.Actualizar(clienteDb);
                await _unidadTrabajo.Guardar();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task Remover(int id)
        {
            try
            {
                var clienteDb = await _unidadTrabajo.Cliente.ObtenerPrimero(c => c.ClienteID == id);
                if (clienteDb == null)
                    throw new TaskCanceledException("El cliente no existe.");
                _unidadTrabajo.Cliente.Remover(clienteDb);
                await _unidadTrabajo.Guardar();
            }
            catch (Exception)
            {

                throw;
            }
        }
    
        public async Task<IEnumerable<ClienteDto>> ObtenerTodos()
        {
            try
            {
                var lista = await _unidadTrabajo.Cliente.ObtenerTodos(
                    orderBy: e => e.OrderBy(e => e.Nombre));
                return _mapper.Map<IEnumerable<ClienteDto>>(lista);
            }
            catch (Exception)
            {

                throw;
            }
        }

        //public async Task<ClienteDto?> BuscarPorCelular(string celular)
        //{
        //    try
        //    {
        //        var cliente = await _unidadTrabajo.Cliente.ObtenerPrimero(c => c.Celular == celular);

        //        if (cliente == null)
        //            return null;

        //        return _mapper.Map<ClienteDto>(cliente);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Error al buscar el cliente por celular: {ex.Message}");
        //    }
        //}


    }
}
