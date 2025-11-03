using System.Net.Http.Headers;

namespace TP_Final_Programacion6.Models
{
    public class AuthTokenHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        // Se inyecta IHttpContextAccessor para poder leer la sesión
        public AuthTokenHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var httpContext = _httpContextAccessor.HttpContext;

            // Leer el token de la sesión (asumiendo que lo guardaste como "JWToken")
            var token = httpContext?.Session.GetString("JWToken");

            if (!string.IsNullOrEmpty(token))
            {
                // Adjuntar el token al encabezado de Autorización
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
