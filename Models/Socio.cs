namespace TP_Final_Programacion6.Models
{
    public class Socio : IDisposable
    {
        public int SocioId { get; set; }
        public int ClubId { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public DateOnly? FechaNacimiento { get; set; }
        public DateOnly FechaAsociado { get; set; } // Carga logica
        public int? Dni { get; set; }
        public int CantidadAsistencias { get; set; } // Carga logica
        public bool Activo { get; set; } // Carga logica

        public List<SocioClub> ListaClub { get; set; } = new();
        private bool _isDisposed = false;
        public void Dispose()
        {
            if (!_isDisposed)
            {
                _isDisposed = true;
            }
        }
    }
    public class SocioClub
    {
        public int idClub { get; set; }
        public string? Nombre { get; set; }
    }
}
