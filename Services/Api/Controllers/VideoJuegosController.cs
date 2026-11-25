using BaseDatos.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("videojuegos")]
public class VideojuegosController : BaseApiController
{
    private readonly VideojuegosRepository repository;
    public VideojuegosController(VideojuegosRepository repository)
    {
        this.repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> ListarVideojuegos()
    {
        var videojuegos = await this.repository.ListarTodos();
        return Ok(videojuegos);
    }

    [HttpGet("{plataforma}")]
    public async Task<IActionResult> ObtenerVideojuegoPorPlataforma(string plataforma)
    {
        var videojuego = await this.repository.ObtenerVideojuegoPorPlataforma(plataforma);
        if (videojuego == null)
        {
            return NotFound($"No existe un videojuego para la plataforma {plataforma}");
        }

        return Ok(videojuego);
    }
}