using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TP_Final_Programacion6.Models;

namespace TP_Final_Programacion6.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsuarioController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClientFactory.CreateClient("ProtectedApiClient");
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public ActionResult Login(LoginRequest? usuario)
        {
            bool esPeticionAjax = HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!esPeticionAjax)
            {
                return RedirectToAction("Index","Home");
            }
            return PartialView(usuario);
        }
        [HttpPost]
        public async Task<ActionResult> Logear(LoginRequest? usuario)
        {
            // Envío de credenciales a la API
            var response = await _httpClient.PostAsJsonAsync("api/Auth/Login", usuario);

            if (response.IsSuccessStatusCode)
            {
                // Deserializar la respuesta
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
                // Almacenar los datos clave en la Sesión
                var session = _httpContextAccessor.HttpContext.Session;
                if (loginResponse.Rol == "Admin") 
                    session.SetString("JWToken", loginResponse.Token);

                session.SetInt32("UserId", loginResponse.UsuarioId);
                session.SetString("UserName", usuario.Username);
                session.SetString("Rol", loginResponse.Rol);
                return Json(new
                {
                    Success = true,
                });
            }

            ModelState.AddModelError(string.Empty, "Credenciales inválidas.");
            return PartialView("Login", usuario);
        }
        [HttpGet]
        public async Task<ActionResult> Logout()
        {
            var session = _httpContextAccessor.HttpContext.Session;

            // Borrar los datos de la Sesión
            // La sesión se utiliza para almacenar el token y el ID del usuario en el servidor.
            session.Remove("JWToken");
            session.Remove("UserId");
            session.Remove("UserName");
            session.Remove("UserId");
            session.Clear(); // Elimina todas las claves de la sesión

            // Cerrar la Sesión de Autenticación por Cookies
            await HttpContext.SignOutAsync("Cookies");

            return Json(new
            {
                Success = true,
            });
        }
        [HttpGet]
        public ActionResult Registro(UsuarioDTO? usuario)
        {
            return PartialView(usuario);
        }
        [HttpPost]
        public async Task<ActionResult> Registrar(UsuarioDTO usuario)
        {
            usuario.Rol = "User";
            usuario.Activo = true;
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.PostAsJsonAsync(
                        $"https://localhost:7236/api/Usuario",
                        usuario
                    );
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Usuario creado exitosamente.");
                        // Socio sociocreado = await response.Content.ReadFromJsonAsync<Socio>();
                        return Json(new
                        {
                            Success = true,
                            redirect = Url.Action("Login")
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de conexión: {ex.Message}");
                return PartialView("Registro", usuario);
            }
            ModelState.AddModelError(string.Empty, "Credenciales inválidas.");
            return PartialView("Registro", usuario);
        }

        [HttpGet]
        public async Task<ActionResult> Lista()
        {
            // Verificacion de URL (en caso de que se ingrese por url, sin pasar por index)
            bool esPeticionAjax = HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!esPeticionAjax)
            {
                return View("~/Views/Home/Index.cshtml");
            }
            List<UsuarioDTO> usuarios = new List<UsuarioDTO>();
            try
            {
                using (HttpClient client = _httpClient)
                {

                    string urlExterna = $"https://localhost:7236/api/Usuario";
                    string response = await client.GetStringAsync(urlExterna);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    usuarios = JsonSerializer.Deserialize<List<UsuarioDTO>>(response, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
            }
            return PartialView("Lista", usuarios);
        }
        [HttpGet]
        public async Task<ActionResult> Detalle(int id)
        {
            // Verificacion de URL (en caso de que se ingrese por url, sin pasar por index)
            bool esPeticionAjax = HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!esPeticionAjax)
            {
                return View("~/Views/Home/Index.cshtml");
            }
            UsuarioDTO usuario = new UsuarioDTO();
            using (HttpClient client = _httpClient)
            {

                string urlExterna = $"https://localhost:7236/api/Usuario/{id}";
                string response = await client.GetStringAsync(urlExterna);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                usuario = JsonSerializer.Deserialize<UsuarioDTO>(response, options);
            }
            return PartialView("Detalle", usuario);
        }
        [HttpGet]
        public ActionResult Agregar(UsuarioDTO? usuario)
        {
            bool esPeticionAjax = HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!esPeticionAjax)
            {
                return View("~/Views/Home/Index.cshtml");
            }
            return PartialView("Agregar", usuario);
        }
        [HttpPost]
        public async Task<ActionResult> AgregarUsuario(UsuarioDTO usuario)
        {
            usuario.Activo = true;
            List<UsuarioDTO> usuarios = new();
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.PostAsJsonAsync(
                        $"https://localhost:7236/api/Usuario",
                        usuario
                    );
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Usuario creado exitosamente.");
                        // Socio sociocreado = await response.Content.ReadFromJsonAsync<Socio>();
                        // Console.WriteLine($"ID del club creado: {sociocreado.ClubId}");
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        // El token expiró o fue revocado por la API. Forzar re-login.
                        return RedirectToAction("Logout", "Usuario");
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Error al crear el usuario. Código: {response.StatusCode}. Contenido: {errorContent}");
                        return RedirectToAction("Agregar", usuario);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de conexión: {ex.Message}");
                return RedirectToAction("Agregar", usuario);
            }
            return RedirectToAction("Lista");
        }
        [HttpGet]
        public async Task<ActionResult> Modificar(int id)
        {
            bool esPeticionAjax = HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!esPeticionAjax)
            {
                return View("~/Views/Home/Index.cshtml");
            }
            UsuarioDTO usuario = new UsuarioDTO();
            try
            {
                using (HttpClient client = _httpClient)
                {

                    string urlExterna = $"https://localhost:7236/api/Usuario/{id}";
                    string response = await client.GetStringAsync(urlExterna);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    usuario = JsonSerializer.Deserialize<UsuarioDTO>(response, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
            }
            return PartialView(usuario);
        }
        [HttpPost]
        public async Task<ActionResult> ModificarUsuario(UsuarioDTO usuario)
        {
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.PutAsJsonAsync(
                        $"https://localhost:7236/api/Usuario",
                        usuario
                    );
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Usuario modificado exitosamente.");
                        // Socio sociocreado = await response.Content.ReadFromJsonAsync<Socio>();
                        // Console.WriteLine($"ID del club creado: {sociocreado.ClubId}");
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Error al modificar al Usuario. Código: {response.StatusCode}. Contenido: {errorContent}");
                        return RedirectToAction("Modificar", new { id = usuario.UsuarioId });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de conexión: {ex.Message}");
                return RedirectToAction("Modificar", new { id = usuario.UsuarioId });
            }
            return RedirectToAction("Lista");
        }
        [HttpGet]
        public async Task<ActionResult> EliminarUsuario(int id)
        {
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.DeleteAsync($"https://localhost:7236/api/Usuario/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Usuario eliminado exitosamente.");
                        // Socio sociocreado = await response.Content.ReadFromJsonAsync<Socio>();
                        // Console.WriteLine($"ID del club creado: {sociocreado.ClubId}");
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Error al eliminar al Usuario. Código: {response.StatusCode}. Contenido: {errorContent}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de conexión: {ex.Message}");
            }
            return RedirectToAction("Lista");
        }
    }
}
