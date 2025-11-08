using API.Errores;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Microsoft.AspNetCore.Mvc.Route("errores")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorController : BaseApiController
    {
        [HttpGet("{codigo}")]
        public IActionResult Error( int codigo)
        {
            return new ObjectResult(new ApiErrorResponse(codigo));


        }
    }
}
