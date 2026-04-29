using System.Collections.Generic;
using System.Threading.Tasks;
using Ejemplo.Entity.Framework.Models;

namespace Ejemplo.Entity.Framework.Services
{
    public interface IUsuarioRepository
    {
        Task<IReadOnlyList<Usuario>> ObtenerTodos();
        Task<Usuario?> CrearUsuario(Usuario usuario);
        Task<bool> EliminarUsuario(int id);
        Task<Usuario?> ActualizarUsuario(Usuario usuario);
    }
}
