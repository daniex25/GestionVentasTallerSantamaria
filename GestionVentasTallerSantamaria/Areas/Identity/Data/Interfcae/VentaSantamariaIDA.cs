using GestionVentasTallerSantamaria.Models.Entidad;

namespace GestionVentasTallerSantamaria.Areas.Identity.Data.Interfcae
{
    public interface VentaSantamariaIDA
    {
        public IEnumerable<VentaSantamaria> GetVentas();
    }
}
