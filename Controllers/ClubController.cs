using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TP_Final_Programacion6.Models;

namespace TP_Final_Programacion6.Controllers
{
    public class ClubController : Controller
    {
        private readonly HttpClient _httpClient;
        public ClubController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ProtectedApiClient");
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
            List<Club> clubs = new List<Club>();
            try
            {
                using (HttpClient client = _httpClient)
                {

                    string urlExterna = $"https://localhost:7236/api/Club";
                    string response = await client.GetStringAsync(urlExterna);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    clubs = JsonSerializer.Deserialize<List<Club>>(response, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
            }
            return PartialView("Lista", clubs);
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
            Club club = new Club();
            using (HttpClient client = _httpClient)
            {

                string urlExterna = $"https://localhost:7236/api/Club/{id}";
                string response = await client.GetStringAsync(urlExterna);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                club = JsonSerializer.Deserialize<Club>(response, options);
            }
            return PartialView("Detalle", club);
        }
        [HttpGet]
        public ActionResult Agregar(Club? club)
        {
            bool esPeticionAjax = HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!esPeticionAjax)
            {
                return View("~/Views/Home/Index.cshtml");
            }
            return PartialView("Agregar", club);
        }
        [HttpPost]
        public async Task<ActionResult> AgregarClub(Club club)
        {
            club.Activo = true;
            List<Club> clubs = new();
            clubs.Add(club);
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.PostAsJsonAsync(
                        $"https://localhost:7236/api/Club",
                        clubs
                    );
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Club creado exitosamente.");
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
                        Console.WriteLine($"Error al crear el club. Código: {response.StatusCode}. Contenido: {errorContent}");
                        return RedirectToAction("Agregar", club);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de conexión: {ex.Message}");
                return RedirectToAction("Agregar", club);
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
            Club club = new Club();
            try
            {
                using (HttpClient client = _httpClient)
                {

                    string urlExterna = $"https://localhost:7236/api/Club/{id}";
                    string response = await client.GetStringAsync(urlExterna);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    club = JsonSerializer.Deserialize<Club>(response, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
            }
            return PartialView(club);
        }
        [HttpPost]
        public async Task<ActionResult> ModificarClub(Club club)
        {
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.PutAsJsonAsync(
                        $"https://localhost:7236/api/Club",
                        club
                    );
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Club modificado exitosamente.");
                        // Socio sociocreado = await response.Content.ReadFromJsonAsync<Socio>();
                        // Console.WriteLine($"ID del club creado: {sociocreado.ClubId}");
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Error al modificar al club. Código: {response.StatusCode}. Contenido: {errorContent}");
                        return RedirectToAction("Modificar", new { id = club.ClubId });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de conexión: {ex.Message}");
                return RedirectToAction("Modificar", new { id = club.ClubId });
            }
            return RedirectToAction("Lista");
        }
        [HttpGet]
        public async Task<ActionResult> EliminarClub(int id)
        {
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.DeleteAsync($"https://localhost:7236/api/Club/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Club eliminado exitosamente.");
                        // Socio sociocreado = await response.Content.ReadFromJsonAsync<Socio>();
                        // Console.WriteLine($"ID del club creado: {sociocreado.ClubId}");
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Error al eliminar al club. Código: {response.StatusCode}. Contenido: {errorContent}");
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
