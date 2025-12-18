namespace Proyecto_DSW_Optica.Models
{
    public class Lente
    {
        public int IdLente { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Marca { get; set; }
        public decimal Precio { get; set; }
        public string Imagen { get; set; } // URL de la imagen
        public int Stock { get; set; }
    }
}
