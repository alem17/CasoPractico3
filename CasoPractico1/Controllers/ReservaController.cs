using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.ListadoHabitacion;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.AgregarReserva;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.ListarReserva;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.ListarReservaPorId;
using CasoPractico1.Abstracciones.ModelosParaUI.Cuenta;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.LogicaDeNegocio.Reserva.AgregarReserva;
using CasoPractico1.LogicaDeNegocio.Reserva.ListarReserva;
using CasoPractico1.LogicaDeNegocio.Reserva.ListarReservaPorId;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace CasoPractico1.Controllers
{
    [CasoPractico1.Filters.AutorizarPorRolAttribute(Roles = RolesDelSistema.Cliente)]
    public class ReservaController : Controller
    {
        private readonly IListarReservaLN _obtenerLaListaDeReservasLN;

        private readonly IListarReservaPorIdLN _obtenerLalistaReservaPorIdLN;
        private readonly IAgregarReservaLN _AgregarReservaLN;

        public ReservaController()
        {
            _obtenerLaListaDeReservasLN = new ListarReservaLN();
            _obtenerLalistaReservaPorIdLN = new ListarReservaPorIdLN();
            _AgregarReservaLN = new AgregarReservaLN();
        }
        public ActionResult Index()
        {
            List<HabitacionesDto> laListaDeHabitaciones = _obtenerLaListaDeReservasLN.Obtener();
            return View(laListaDeHabitaciones);
        }

        public ActionResult Details(int idDeLaReservaABuscar)
        {
            var laReservaEnBaseDeDatos = _obtenerLalistaReservaPorIdLN.Obtener(idDeLaReservaABuscar);

            if (laReservaEnBaseDeDatos == null)
            {
                TempData["Mensaje"] = "Estimado usuario, no se ha encontrado la reserva, favor realice una";
                return RedirectToAction("Index");
            }

            return View(laReservaEnBaseDeDatos);
        }

        [HttpGet]
        public JsonResult BuscarPorMatricula(int idDeLaReservaABuscar)
        {
            var laReservaEnBaseDeDatos = _obtenerLalistaReservaPorIdLN.Obtener(idDeLaReservaABuscar);

            if (laReservaEnBaseDeDatos == null)
            {
                TempData["Mensaje"] = "Estimado usuario, no se ha encontrado la reserva, favor realice una";
                return Json(new { encontrada = false }, JsonRequestBehavior.AllowGet);
            }

            string elHtmlDelDetalle = RenderizarVistaParcialComoCadena("_DetalleReservaParcial", laReservaEnBaseDeDatos);
            return Json(new { encontrada = true, html = elHtmlDelDetalle }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Create(int id_habitacion , decimal p_costoreserva , decimal p_costolimpieza)
        {
            var modelo = new ReservaAdministrativaDto
            {
                IdHabitacion = id_habitacion,
                CostoDeReserva = p_costoreserva,
                CostoDeLimpieza = p_costolimpieza

            };

            return View(modelo);
        }

        [HttpPost]
        public async Task<ActionResult> Create(ReservaAdministrativaDto laReservaParaGuardar)
        {
            try
            {
                int idDeLaNuevaReserva = await _AgregarReservaLN.Agregar(laReservaParaGuardar, laReservaParaGuardar.IdHabitacion);

                if (idDeLaNuevaReserva > 0)
                {
                    TempData["Mensaje"] = "La reserva se guardó correctamente.";
                    return RedirectToAction("Details", new { idDeLaReservaABuscar = idDeLaNuevaReserva });
                }

                ViewBag.Mensaje = "No se pudo guardar la reserva.";
                return View(laReservaParaGuardar);
            }
            catch (Exception ex)
            {
                var error = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;

                ViewBag.Mensaje = " Error al guardar la reserva: " + error;

                System.Diagnostics.Debug.WriteLine(ex.ToString());

                return View(laReservaParaGuardar);
            }

        }

        public ActionResult Edit(int id)
        {
            return View();
        }

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int id)
        {
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        private string RenderizarVistaParcialComoCadena(string nombreDeLaVistaParcial, object elModelo)
        {
            ViewData.Model = elModelo;

            using (var elEscritor = new StringWriter())
            {
                var elMotorDeVista = ViewEngines.Engines.FindPartialView(ControllerContext, nombreDeLaVistaParcial);
                var elContextoDeVista = new ViewContext(ControllerContext, elMotorDeVista.View, ViewData, TempData, elEscritor);
                elMotorDeVista.View.Render(elContextoDeVista, elEscritor);
                return elEscritor.ToString();
            }
        }
    }
}
