using System.ComponentModel.DataAnnotations;

namespace GestionVentasTallerSantamaria.Models.Entidad
{
    public class VehiculoSantamaria
    {
        [Key]
        [Display(Name = "ID")]
        public int idVehiculoSantamaria { get; set; }

        [Display(Name = "Modelo")]
        public string modeloSantamaria { get; set; }

        [Display(Name = "Marca")]
        public string marcaSantamaria { get; set; }
        public ICollection<VentaSantamaria> VentaSantamaria { get; set; }
    }
}
