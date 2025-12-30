using GestionVentasTallerSantamaria.Areas.Identity.Data.Interfcae;
using GestionVentasTallerSantamaria.Data;
using GestionVentasTallerSantamaria.Models.Entidad;
using Microsoft.EntityFrameworkCore;

namespace GestionVentasTallerSantamaria.Areas.Identity.Data.AccesoDatos
{
    public class VentaSantamariaDA : VentaSantamariaIDA
    {
        public IEnumerable<VentaSantamaria> GetVentas()
        {
            var listado = new List<VentaSantamaria>();
            using(var db = new GestionVentasTallerSantamariaContext())
            {
                listado = db.VentaSantamaria.Include(x => x.ProductoSantamaria)
                    .Include(x => x.VehiculoSantamaria).ToList();
            }
            return listado;
        }
    }
}
