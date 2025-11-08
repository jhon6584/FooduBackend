using BLL.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs;
using System.Net;

namespace API.Controllers
{
    public class ClienteController : BaseApiController
    {
        private readonly IClienteServicio _clienteServicio;
        private ApiResponse _response;

        public ClienteController(IClienteServicio clienteServicio)
        {
            _clienteServicio = clienteServicio;
            _response = new ApiResponse();
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                _response.Resultado = await _clienteServicio.ObtenerTodos();
                _response.IsExitoso = true;
                _response.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _response.IsExitoso = false;
                _response.Mensaje = ex.Message;
                _response.StatusCode = HttpStatusCode.BadRequest;
            }
            return Ok(_response);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(ClienteDto modeloDto)
        {
            try
            {
                await _clienteServicio.Agregar(modeloDto);
                _response.IsExitoso = true;
                _response.StatusCode = HttpStatusCode.Created;
            }
            catch (Exception ex)
            {
                _response.IsExitoso = false;
                _response.Mensaje = ex.Message;
                _response.StatusCode = HttpStatusCode.BadRequest;
            }
            return Ok(_response);
        }

        //[HttpPost]
        //public async Task<IActionResult> BuscarOCrear(ClienteDto modeloDto)
        //{
        //    try
        //    {
        //        // Buscar si ya existe un cliente con el mismo celular
        //        var clienteExistente = await _clienteServicio.BuscarPorCelular(modeloDto.Celular);

        //        if (clienteExistente != null)
        //        {
        //            // Ya existe → retornar el cliente encontrado
        //            _response.Resultado = clienteExistente;
        //            _response.Mensaje = "El cliente ya existe.";
        //            _response.IsExitoso = true;
        //            _response.StatusCode = HttpStatusCode.OK;
        //        }
        //        else
        //        {
        //            // No existe → crear nuevo cliente
        //            var nuevoCliente = await _clienteServicio.Agregar(modeloDto);
        //            _response.Resultado = nuevoCliente;
        //            _response.Mensaje = "Cliente creado correctamente.";
        //            _response.IsExitoso = true;
        //            _response.StatusCode = HttpStatusCode.Created;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _response.IsExitoso = false;
        //        _response.Mensaje = ex.Message;
        //        _response.StatusCode = HttpStatusCode.BadRequest;
        //    }

        //    return Ok(_response);
        //}


        [HttpPut]
        public async Task<IActionResult> Editar(ClienteDto modeloDto)
        {
            try
            {
                await _clienteServicio.Actualizar(modeloDto);
                _response.IsExitoso = true;
                _response.StatusCode = HttpStatusCode.NoContent;
            }
            catch (Exception ex)
            {
                _response.IsExitoso = false;
                _response.Mensaje = ex.Message;
                _response.StatusCode = HttpStatusCode.BadRequest;
            }
            return Ok(_response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _clienteServicio.Remover(id);
                _response.IsExitoso = true;
                _response.StatusCode = HttpStatusCode.NoContent;
            }
            catch (Exception ex)
            {
                _response.IsExitoso = false;
                _response.Mensaje = ex.Message;
                _response.StatusCode = HttpStatusCode.BadRequest;
            }
            return Ok(_response);
   
        }    
    }
}
