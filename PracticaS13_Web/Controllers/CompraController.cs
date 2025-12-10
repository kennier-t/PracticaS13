using PracticaS13_Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace PracticaS13_Web.Controllers
{
    public class CompraController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly IConfiguration _configuration;
        public CompraController(IHttpClientFactory http, IConfiguration configuration)
        {
            _http = http;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Consulta()
        {
            using (var context = _http.CreateClient())
            {
                var urlApi = _configuration["Valores:UrlAPI"] + "Compra/ConsultarCompras";
                var respuesta = context.GetAsync(urlApi).Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    var datosApi = respuesta.Content.ReadFromJsonAsync<List<CompraModel>>().Result;
                    return View(datosApi);
                }

                ViewBag.Mensaje = "No hay compras registradas";
                return View(new List<CompraModel>());
            }
        }

        [HttpGet]
        public IActionResult Registro()
        {
            using (var context = _http.CreateClient())
            {
                var urlApi = _configuration["Valores:UrlAPI"] + "Compra/ConsultarComprasPendientes";
                var respuesta = context.GetAsync(urlApi).Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    var datosApi = respuesta.Content.ReadFromJsonAsync<List<CompraModel>>().Result;
                    ViewBag.Compras = datosApi;
                }
                else
                {
                    ViewBag.Compras = new List<CompraModel>();
                }

                return View();
            }
        }

        [HttpPost]
        public IActionResult Registro(AbonoModel datos)
        {
            using (var context = _http.CreateClient())
            {
                var urlApi = _configuration["Valores:UrlAPI"] + "Compra/RegistrarAbono";
                var respuesta = context.PostAsJsonAsync(urlApi, datos).Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToAction("Consulta");
                }

                ViewBag.Mensaje = "Error al registrar el abono";
                
                var urlApiCompras = _configuration["Valores:UrlAPI"] + "Compra/ConsultarComprasPendientes";
                var respuestaCompras = context.GetAsync(urlApiCompras).Result;
                if (respuestaCompras.IsSuccessStatusCode)
                {
                    var datosApi = respuestaCompras.Content.ReadFromJsonAsync<List<CompraModel>>().Result;
                    ViewBag.Compras = datosApi;
                }
                else
                {
                    ViewBag.Compras = new List<CompraModel>();
                }

                return View();
            }
        }

        [HttpGet]
        public IActionResult ObtenerSaldo(long Id_Compra)
        {
            using (var context = _http.CreateClient())
            {
                var urlApi = _configuration["Valores:UrlAPI"] + "Compra/ConsultarSaldoCompra?Id_Compra=" + Id_Compra;
                var respuesta = context.GetAsync(urlApi).Result;

                if (respuesta.IsSuccessStatusCode)
                {
                    var datosApi = respuesta.Content.ReadFromJsonAsync<CompraModel>().Result;
                    return Json(datosApi);
                }

                return Json(null);
            }
        }
    }
}
