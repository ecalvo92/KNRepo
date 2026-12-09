using KN_WEB.EF;
﻿using KN_WEB.Filters;
using KN_WEB.Models;
using KN_WEB.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace KN_WEB.Controllers
{
    [ValidarAdmin]
    public class AdminController : Controller
    {
        UserIdService userIdService = new UserIdService();

        [HttpGet]
        public ActionResult Monitor()
        {
            var model = new MonitorModel();

            try
            {
                using (var context = new KN_BDEntities())
                {
                    model.LibrosVendidos = context.tPagoDetalle.Sum(x => (int?)x.Cantidad) ?? 0;
                    model.TotalRecaudado = context.tPago.Sum(x => (decimal?)x.TotalPagado) ?? 0;

                    model.TopClientes = context.tPago
                        .GroupBy(x => new { x.IdUsuario, x.tUsuario.NombreCompleto })
                        .Select(g => new ItemGrafico { Nombre = g.Key.NombreCompleto, Valor = g.Count() })
                        .OrderByDescending(x => x.Valor)
                        .ThenBy(x => x.Nombre)
                        .Take(5)
                        .ToList();

                    model.TopLibros = context.tPagoDetalle
                        .GroupBy(x => new { x.IdLibro, x.tLibro.Titulo })
                        .Select(g => new ItemGrafico { Nombre = g.Key.Titulo, Valor = g.Sum(d => d.Cantidad) })
                        .OrderByDescending(x => x.Valor)
                        .ThenBy(x => x.Nombre)
                        .Take(5)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Se presentó un error, consulte con el administrador.";
                userIdService.RegistrarError(ex.Message, RouteData.Values["controller"] + " - " + RouteData.Values["action"]);
            }

            return View(model);
        }
    }
}