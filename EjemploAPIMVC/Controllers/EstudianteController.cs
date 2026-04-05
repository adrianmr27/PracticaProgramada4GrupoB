using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using EjemploAPIMVC.Models;

namespace EjemploAPIMVC.Controllers
{
    public class EstudianteController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;

        public EstudianteController(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        // GET: /Estudiante/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = httpClientFactory.CreateClient("EstudianteApi");

            try
            {
                var response = await client.GetAsync($"api/estudiante/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                using var stream = await response.Content.ReadAsStreamAsync();
                var estudiante = await JsonSerializer.DeserializeAsync<EstudianteDto>(stream, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (estudiante == null)
                    return NotFound();

                return View(estudiante);
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo obtener el estudiante desde la API.");
                return View();
            }
        }

        // GET: /Estudiante/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Estudiante/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EstudianteDto estudiante)
        {
            if (!ModelState.IsValid)
                return View(estudiante);

            var client = httpClientFactory.CreateClient("EstudianteApi");

            try
            {
                var json = JsonSerializer.Serialize(estudiante);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync("api/estudiante", content);
                response.EnsureSuccessStatusCode();

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo crear el estudiante en la API.");
                return View(estudiante);
            }
        }

        // GET: /Estudiante/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = httpClientFactory.CreateClient("EstudianteApi");

            try
            {
                var response = await client.GetAsync($"api/estudiante/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                using var stream = await response.Content.ReadAsStreamAsync();
                var estudiante = await JsonSerializer.DeserializeAsync<EstudianteDto>(stream, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (estudiante == null)
                    return NotFound();

                return View(estudiante);
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo obtener el estudiante desde la API.");
                return View();
            }
        }

        // POST: /Estudiante/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EstudianteDto estudiante)
        {
            if (id != estudiante.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(estudiante);

            var client = httpClientFactory.CreateClient("EstudianteApi");

            try
            {
                var json = JsonSerializer.Serialize(estudiante);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync($"api/estudiante/{id}", content);
                response.EnsureSuccessStatusCode();

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo actualizar el estudiante en la API.");
                return View(estudiante);
            }
        }

        // GET: /Estudiante/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = httpClientFactory.CreateClient("EstudianteApi");

            try
            {
                var response = await client.GetAsync($"api/estudiante/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                using var stream = await response.Content.ReadAsStreamAsync();
                var estudiante = await JsonSerializer.DeserializeAsync<EstudianteDto>(stream, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (estudiante == null)
                    return NotFound();

                return View(estudiante);
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo obtener el estudiante desde la API.");
                return View();
            }
        }

        // POST: /Estudiante/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = httpClientFactory.CreateClient("EstudianteApi");

            try
            {
                var response = await client.DeleteAsync($"api/estudiante/{id}");
                response.EnsureSuccessStatusCode();

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo eliminar el estudiante en la API.");
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        // GET: /Estudiante
        public async Task<IActionResult> Index()
        {
            var client = httpClientFactory.CreateClient("EstudianteApi");

            try
            {
                var response = await client.GetAsync("api/estudiante");
                response.EnsureSuccessStatusCode();

                using var stream = await response.Content.ReadAsStreamAsync();
                var estudiantes = await JsonSerializer.DeserializeAsync<List<EstudianteDto>>(stream, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<EstudianteDto>();

                return View(estudiantes);
            }
            catch (HttpRequestException)
            {
                // In a real app, log the error and show a friendly message.
                ModelState.AddModelError(string.Empty, "No se pudo obtener la lista de estudiantes desde la API.");
                return View(new List<EstudianteDto>());
            }
        }
    }
}
