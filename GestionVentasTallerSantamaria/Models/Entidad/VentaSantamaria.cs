using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GestionVentasTallerSantamaria.Models.Entidad
{
    public class VentaSantamaria
    {
        [Key]
        [Display(Name = "ID")]
        public int idVentaSantamaria { get; set; }

        public int idProductoSantamaria { get; set; }
        [ForeignKey("idProductoSantamaria")]
        [JsonIgnore]
        public virtual ProductoSantamaria ? ProductoSantamaria { get; set; }

        public int idVehiculoSantamaria { get; set; }
        [ForeignKey("idVehiculoSantamaria")]
        [JsonIgnore]
        public virtual VehiculoSantamaria ? VehiculoSantamaria { get; set; }

        [Display(Name = "Registro")]
        public DateTime Registro { get; set; }

        [Display(Name = "Modificación")]
        public DateTime Modificación { get; set; }
    }
}
