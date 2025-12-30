using System.ComponentModel.DataAnnotations;

namespace GestionVentasTallerSantamaria.Models.Entidad
{
    public class ProductoSantamaria
    {
        [Key]
        [Display(Name = "ID")]
        public int idProductoSantamaria { get; set; }

        [Display(Name = "Producto")]
        public string productoSantamaria { get; set; }

        [Display(Name = "Empresa")]
        public string empresaProductoSantamaria { get; set; }

        [Display(Name = "Calidad")]
        public string calidadProductoSantamaria { get; set; }

        [Display(Name = "Precio")]
        public double precioProductoSantamaria { get; set; }

        public ICollection<VentaSantamaria> VentaSantamaria { get; set; }
    }
}
