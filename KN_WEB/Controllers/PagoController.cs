using KN_WEB.EF;
using KN_WEB.Filters;
using KN_WEB.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace KN_WEB.Controllers
{
    [ValidarSesion]
    public class PagoController : Controller
    {
        UserIdService userIdService = new UserIdService();

        [HttpGet]
        public ActionResult VerMisPagos()
        {
            var idUsuario = int.Parse(Session["IdUsuario"].ToString());
            var pagos = new List<tPago>();

            try
            {
                using (var context = new KN_BDEntities())
                {
                    pagos = context.tPago.Where(x => x.IdUsuario == idUsuario).ToList();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Se presentó un error, consulte con el administrador.";
                userIdService.RegistrarError(ex.Message, RouteData.Values["controller"] + " - " + RouteData.Values["action"]);
            }

            return View(pagos);
        }

        [HttpGet]
        public ActionResult VerDetallePago(int idPago)
        {
            try
            {
                using (var context = new KN_BDEntities())
                {
                    var detallesPago = context.tPagoDetalle
                        .Where(x => x.IdPago == idPago)
                        .Select(x => new
                        {
                            Titulo = x.tLibro.Titulo,
                            Autor = x.tLibro.Autor,
                            Cantidad = x.Cantidad,
                            Precio = x.Precio
                        })
                        .ToList();

                    return Json(detallesPago, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                userIdService.RegistrarError(ex.Message, RouteData.Values["controller"] + " - " + RouteData.Values["action"]);
                return new HttpStatusCodeResult(500);
            }
        }
    }
}