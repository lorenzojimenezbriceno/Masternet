using Microsoft.EntityFrameworkCore;

namespace MasterNet.Persistence;

public class MasterNetDbContext : DbContext
{
    // 1. Cadena de conexion
    // 2. Mapear modelos, sobreescribir OnModelCreating
    // 3. Cargar data prueba, agregar data en modelos
    // 4. Declarar modelos como propiedades del context 
}
