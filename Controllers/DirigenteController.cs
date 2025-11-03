using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TP_Final_Programacion6.Models;

namespace TP_Final_Programacion6.Controllers
{
    public class DirigenteController : Controller
    {
        private readonly HttpClient _httpClient;
        public DirigenteController(IHttpClientFactory httpClientFactory)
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
            List<Dirigente> dirigentes = new List<Dirigente>();
            try
            {
                using (HttpClient client = _httpClient)
                {

                    string urlExterna = $"https://localhost:7236/api/Dirigente";
                    string response = await client.GetStringAsync(urlExterna);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    dirigentes = JsonSerializer.Deserialize<List<Dirigente>>(response, options);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
            }
            return PartialView("Lista", dirigentes);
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
            Dirigente dirigente = new Dirigente();
            using (HttpClient client = _httpClient)
            {

                string urlExterna = $"https://localhost:7236/api/Dirigente/{id}";
                string response = await client.GetStringAsync(urlExterna);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                dirigente = JsonSerializer.Deserialize<Dirigente>(response, options);
            }
            return PartialView("Detalle", dirigente);
        }
        [HttpGet]
        public async Task<ActionResult> Agregar(Dirigente? dirigente)
        {
            bool esPeticionAjax = HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!esPeticionAjax)
            {
                return View("~/Views/Home/Index.cshtml");
            }
            List<Club> clubes = new List<Club>();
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
                    clubes = JsonSerializer.Deserialize<List<Club>>(response, options);
                }
                foreach (Club club in clubes)
                {
                    dirigente.ListaClub.Add(new DirigenteClub
                    {
                        ClubId = club.ClubId,
                        Nombre = club.Nombre
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
            }
            return PartialView("Agregar", dirigente);
        }
        [HttpPost]
        public async Task<ActionResult> AgregarDirigente(Dirigente dirigente)
        {
            dirigente.Activo = true;
            List<Dirigente> dirigentes = new();
            dirigentes.Add(dirigente);
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.PostAsJsonAsync(
                        $"https://localhost:7236/api/Dirigente",
                        dirigentes
                    );
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Dirigente creado exitosamente.");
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
                        Console.WriteLine($"Error al crear dirigente. Código: {response.StatusCode}. Contenido: {errorContent}");
                        return RedirectToAction("Agregar", dirigente);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de conexión: {ex.Message}");
                return RedirectToAction("Agregar", dirigente);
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
            Dirigente dirigente = new Dirigente();
            List<Club> clubes = new List<Club>();
            try
            {
                using (HttpClient client = _httpClient)
                {

                    string urlExterna = $"https://localhost:7236/api/Dirigente/{id}";
                    string response = await client.GetStringAsync(urlExterna);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    dirigente = JsonSerializer.Deserialize<Dirigente>(response, options);
                    urlExterna = $"https://localhost:7236/api/Club";
                    response = await client.GetStringAsync(urlExterna);
                    options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    clubes = JsonSerializer.Deserialize<List<Club>>(response, options);
                    foreach (Club club in clubes)
                    {
                        dirigente.ListaClub.Add(new DirigenteClub
                        {
                            ClubId = club.ClubId,
                            Nombre = club.Nombre
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
            }
            return PartialView(dirigente);
        }
        [HttpPost]
        public async Task<ActionResult> ModificarDirigente(Dirigente dirigente)
        {
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.PutAsJsonAsync(
                        $"https://localhost:7236/api/Dirigente",
                        dirigente
                    );
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Dirigente modificado exitosamente.");
                        // Socio sociocreado = await response.Content.ReadFromJsonAsync<Socio>();
                        // Console.WriteLine($"ID del club creado: {sociocreado.ClubId}");
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Error al modificar al dirigente. Código: {response.StatusCode}. Contenido: {errorContent}");
                        return RedirectToAction("Modificar", new { id = dirigente.DirigenteId });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de conexión: {ex.Message}");
                return RedirectToAction("Modificar", new { id = dirigente.DirigenteId });
            }
            return RedirectToAction("Lista");
        }
        [HttpGet]
        public async Task<ActionResult> EliminarDirigente(int id)
        {
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.DeleteAsync($"https://localhost:7236/api/Dirigente/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Dirigente eliminado exitosamente.");
                        // Socio sociocreado = await response.Content.ReadFromJsonAsync<Socio>();
                        // Console.WriteLine($"ID del club creado: {sociocreado.ClubId}");
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Error al eliminar al dirigente. Código: {response.StatusCode}. Contenido: {errorContent}");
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
