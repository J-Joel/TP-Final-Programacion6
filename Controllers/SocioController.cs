using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TP_Final_Programacion6.Models;

namespace TP_Final_Programacion6.Controllers
{
    public class SocioController : Controller
    {
        private readonly HttpClient _httpClient;
        public SocioController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ProtectedApiClient");
        }

        [HttpGet]
        public async Task<ActionResult> Lista()
        {
            // Verificacion de URL (en caso de que se ingrese por url, sin pasar por index)
            bool esPeticionAjax = HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!esPeticionAjax) {
                return View("~/Views/Home/Index.cshtml");
            }
            List<Socio> socios = new List<Socio>();
            try
            {
                using (HttpClient client = _httpClient)
                {

                    string urlExterna = $"https://localhost:7236/api/Socio";
                    string response = await client.GetStringAsync(urlExterna);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    socios = JsonSerializer.Deserialize<List<Socio>>(response, options);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error: " + ex);
            }
            return PartialView("Lista", socios);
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
            Socio socio = new Socio();
            using (HttpClient client = _httpClient)
            {

                string urlExterna = $"https://localhost:7236/api/Socio/{id}";
                string response = await client.GetStringAsync(urlExterna);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                socio = JsonSerializer.Deserialize<Socio>(response, options);
            }
            return PartialView("Detalle", socio);
        }
        [HttpGet]
        public async Task<ActionResult> Agregar(Socio? socio)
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
                    socio.ListaClub.Add(new SocioClub
                    {
                        idClub = club.ClubId,
                        Nombre = club.Nombre
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
            }
            return PartialView("Agregar", socio);
        }
        [HttpPost]
        public async Task<ActionResult> AgregarSocio(Socio socio)
        {
            socio.FechaAsociado = DateOnly.FromDateTime(DateTime.Now);
            socio.CantidadAsistencias = 0;
            socio.Activo = true;
            List<Socio> socios = new List<Socio>();
            socios.Add(socio);
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.PostAsJsonAsync(
                        $"https://localhost:7236/api/Socio",
                        socios
                    );
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Socio creado exitosamente.");
                        // Socio sociocreado = await response.Content.ReadFromJsonAsync<Socio>();
                        // Console.WriteLine($"ID del club creado: {sociocreado.ClubId}");
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        // El token expiró o fue revocado por la API. Forzar re-login.
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Error al crear socio. Código: {response.StatusCode}. Contenido: {errorContent}");
                        return RedirectToAction("Agregar", socio);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de conexión: {ex.Message}");
                return RedirectToAction("Agregar", socio);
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
            Socio socio = new Socio();
            List<Club> clubes = new List<Club>();
            try
            {
                using (HttpClient client = _httpClient)
                {

                    string urlExterna = $"https://localhost:7236/api/Socio/{id}";
                    string response = await client.GetStringAsync(urlExterna);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    socio = JsonSerializer.Deserialize<Socio>(response, options);
                    urlExterna = $"https://localhost:7236/api/Club";
                    response = await client.GetStringAsync(urlExterna);
                    options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    clubes = JsonSerializer.Deserialize<List<Club>>(response, options);
                    foreach (Club club in clubes)
                    {
                        socio.ListaClub.Add(new SocioClub
                        {
                            idClub = club.ClubId,
                            Nombre = club.Nombre
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex);
            }
            return PartialView(socio);
        }
        [HttpPost]
        public async Task<ActionResult> ModificarSocio(Socio socio)
        {
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.PutAsJsonAsync(
                        $"https://localhost:7236/api/Socio",
                        socio
                    );
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Socio modificado exitosamente.");
                        // Socio sociocreado = await response.Content.ReadFromJsonAsync<Socio>();
                        // Console.WriteLine($"ID del club creado: {sociocreado.ClubId}");
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Error al modificar al socio. Código: {response.StatusCode}. Contenido: {errorContent}");
                        return RedirectToAction("Modificar", new { id = socio.SocioId} );
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de conexión: {ex.Message}");
                return RedirectToAction("Modificar", new { id = socio.SocioId});
            }
            return RedirectToAction("Lista");
        }
        [HttpGet]
        public async Task<ActionResult> EliminarSocio(int id)
        {
            try
            {
                using (HttpClient client = _httpClient)
                {
                    HttpResponseMessage response = await client.DeleteAsync($"https://localhost:7236/api/Socio/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Socio eliminado exitosamente.");
                        // Socio sociocreado = await response.Content.ReadFromJsonAsync<Socio>();
                        // Console.WriteLine($"ID del club creado: {sociocreado.ClubId}");
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Error al eliminar al socio. Código: {response.StatusCode}. Contenido: {errorContent}");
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
