namespace TP_Final_Programacion6.Models
{
    public class UsuarioDTO : IDisposable
    {
        // Modelo a mostrar al usuario, se protejen los datos sensibles
        public int UsuarioId { get; set; }
        public string? UsuarioNombre { get; set; }
        public string? Contraseña { get; set; } // Por defecto a mostrar ***** [GET]
        public string? Rol { get; set; } // Carga logica
        public bool Activo { get; set; } // Carga logica

        private bool _isDisposed = false;
        public void Dispose()
        {
            if (!_isDisposed)
            {
                _isDisposed = true;
            }
        }
    }
}
