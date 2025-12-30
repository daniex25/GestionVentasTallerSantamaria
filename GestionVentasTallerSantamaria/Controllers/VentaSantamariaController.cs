using GestionVentasTallerSantamaria.Areas.Identity.Data.Interfcae;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace GestionVentasTallerSantamaria.Controllers
{
    public class VentaSantamariaController : Controller
    {
        private readonly VentaSantamariaIDA ventaSantamariaDA;

        public VentaSantamariaController(VentaSantamariaIDA ventaSantamariaDA)
        {
            this.ventaSantamariaDA = ventaSantamariaDA;
        }

        public IActionResult ListadoVentaSantamaria(int page = 1)
        {
            var pageNumber = page;
            var modelo = ventaSantamariaDA.GetVentas();
            var informacionDB = modelo.OrderByDescending(x => x.idVentaSantamaria).
                ToList().ToPagedList(pageNumber, 6);
            return View(informacionDB);
        }
    }
}
