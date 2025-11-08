namespace API.Errores
{
    public class ApiErrorResponse
    {
        public ApiErrorResponse(int statusCode, string message = null)
        {
            StatusCode = statusCode;
            Message = message ?? GetMensajeStatusCode(StatusCode);
        }

        public int StatusCode { get; set; }
        public string Message { get; set; }

        private string GetMensajeStatusCode(int statusCode)
        {
            return statusCode switch
            {
                400 => "Solicitud incorrecta",
                401 => "No autorizado para este recurso",
                403 => "Prohibido",
                404 => "No encontrado",
                500 => "Error interno del servidor",
                _ => null
            };
        }
    }
}
