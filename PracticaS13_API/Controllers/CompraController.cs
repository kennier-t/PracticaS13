using Dapper;
using PracticaS13_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace PracticaS13_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompraController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public CompraController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        [Route("ConsultarCompras")]
        public IActionResult ConsultarCompras()
        {
            using (var context = new SqlConnection(_configuration["ConnectionStrings:BDConnection"]))
            {
                var parametros = new DynamicParameters();
                var resultado = context.Query<DatosCompraResponseModel>("ConsultarCompras", parametros, commandType: System.Data.CommandType.StoredProcedure);
                return Ok(resultado);
            }
        }

        [HttpGet]
        [Route("ConsultarComprasPendientes")]
        public IActionResult ConsultarComprasPendientes()
        {
            using (var context = new SqlConnection(_configuration["ConnectionStrings:BDConnection"]))
            {
                var parametros = new DynamicParameters();
                var resultado = context.Query<DatosCompraResponseModel>("ConsultarComprasPendientes", parametros, commandType: System.Data.CommandType.StoredProcedure);
                return Ok(resultado);
            }
        }

        [HttpGet]
        [Route("ConsultarSaldoCompra")]
        public IActionResult ConsultarSaldoCompra(long Id_Compra)
        {
            using (var context = new SqlConnection(_configuration["ConnectionStrings:BDConnection"]))
            {
                var parametros = new DynamicParameters();
                parametros.Add("@Id_Compra", Id_Compra);
                var resultado = context.QueryFirstOrDefault<DatosCompraResponseModel>("ConsultarSaldoCompra", parametros, commandType: System.Data.CommandType.StoredProcedure);
                return Ok(resultado);
            }
        }

        [HttpPost]
        [Route("RegistrarAbono")]
        public IActionResult RegistrarAbono(RegistrarAbonoRequestModel datos)
        {
            using (var context = new SqlConnection(_configuration["ConnectionStrings:BDConnection"]))
            {
                var parametros = new DynamicParameters();
                parametros.Add("@Id_Compra", datos.Id_Compra);
                parametros.Add("@Monto", datos.Monto);
                context.Execute("RegistrarAbono", parametros, commandType: System.Data.CommandType.StoredProcedure);
                return Ok();
            }
        }
    }
}
