using Ejemplo.Entity.Framework.Models;
using Microsoft.EntityFrameworkCore;

namespace Ejemplo.Entity.Framework.Services
{
    public class UsuarioService : IUsuarioRepository
    {
        private readonly AppDbContext _db;

        public UsuarioService(AppDbContext db) 
        { 
            _db = db;
        }

        public async Task<IReadOnlyList<Usuario>> ObtenerTodos()
        {
            ////en vez de escribir la query y pasarla a json, esto me trae los usuarios
            //return await _db.Usuarios.AsNoTracking().ToListAsync();

            //si quiero q me los retorne en orden:
            return await _db.Usuarios.AsNoTracking().OrderBy(u => u.Id).ToListAsync();
        }

        // Alta: crea un usuario y devuelve la entidad creada (con Id asignado)
        public async Task<Usuario?> CrearUsuario(Usuario usuario)
        {
            if (usuario == null)
            {
                return null;
            }

            await _db.Usuarios.AddAsync(usuario);
            await _db.SaveChangesAsync();
            return usuario;
        }

        // Baja: elimina un usuario por Id, devuelve true si se eliminó, false si no se encontró
        public async Task<bool> EliminarUsuario(int id)
        {
            var usuario = await _db.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return false;
            }

            _db.Usuarios.Remove(usuario);
            await _db.SaveChangesAsync();
            return true;
        }

        // Modificación: actualiza campos básicos del usuario y devuelve la entidad actualizada o null si no existe
        public async Task<Usuario?> ActualizarUsuario(Usuario usuario)
        {
            if (usuario == null)
            {
                return null;
            }

            var existente = await _db.Usuarios.FindAsync(usuario.Id);
            if (existente == null)
            {
                return null;
            }

            // Actualizar sólo los campos permitidos (ejemplo: Nombre, Apellido, Email, Telefono)
            existente.Nombre = usuario.Nombre;
            existente.Apellido = usuario.Apellido;
            existente.Email = usuario.Email;
            existente.Telefono = usuario.Telefono;

            // Marcar entidad como modificada (opcional, EF detectará cambios si la entidad está trackeada)
            _db.Usuarios.Update(existente);
            await _db.SaveChangesAsync();

            return existente;
        }
    }
}
