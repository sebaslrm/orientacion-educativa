using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BaseDatos.Documents;

[BsonIgnoreExtraElements]
public class Videojuego
{
    public ObjectId Id { get; set; }

    [BsonElement("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [BsonElement("plataforma")]
    public string Plataforma { get; set; } = string.Empty;

    [BsonElement("desarrolladora")]
    public string Desarrolladora { get; set; } = string.Empty;

    [BsonElement("anioLanzamiento")]
    public int AnioLanzamiento { get; set; }

    [BsonElement("genero")]
    public string Genero { get; set; } = string.Empty;

    [BsonElement("clasificacionEdad")]
    public string ClasificacionEdad { get; set; } = string.Empty;
}