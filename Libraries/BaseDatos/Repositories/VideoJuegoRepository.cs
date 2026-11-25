using BaseDatos.Documents;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace BaseDatos.Repositories;

public class VideojuegosRepository : Repository
{
    private readonly IMongoCollection<Videojuego> videojuegos;
    public VideojuegosRepository(IMongoClient client, IOptions<MongoDbSettings> options) : base(client, options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        this.videojuegos = db.GetCollection<Videojuego>("videojuegos");
    }

    public async Task<List<Videojuego>> ListarTodos()
    {
        var videojuegos = await this.videojuegos.FindAsync(x => true);
        return videojuegos.ToList();
    }

    public async Task<Videojuego?> ObtenerVideojuegoPorPlataforma(string plataforma)
    {
        var respuesta = await this.videojuegos.FindAsync(x => x.Plataforma == plataforma);
        var videojuego = await respuesta.FirstOrDefaultAsync();

        return videojuego;
    }
}