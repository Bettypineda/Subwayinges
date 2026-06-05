namespace SubwayInges.Models
{
    public class Ingeniero
    {
        public string NombreBase { get; set; }
        public string Rol { get; set; }
        public string Imagen { get; set; }
        public string Habilidad { get; set; }

        // Agrega el prefijo corporativo automáticamente
        public string NombreCompleto => $"Ing. {NombreBase}";
    }
}