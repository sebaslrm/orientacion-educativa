using BaseDatos.Documents;
using BaseDatos.Repositories;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace Api.Controllers;

[Route("pases-salida")]
public class PasesSalidaController : BaseApiController
{
    private readonly PasesSalidaRepository pasesSalidaRepository;
    private readonly AlumnosRepository alumnosRepository;

    public PasesSalidaController(
        PasesSalidaRepository pasesSalidaRepository,
        AlumnosRepository alumnosRepository)
    {
        this.pasesSalidaRepository = pasesSalidaRepository;
        this.alumnosRepository = alumnosRepository;
    }

    // Operación 1: GET /pases-salida/{numControl}
    [HttpGet("{numControl:long}")]
    public async Task<IActionResult> ConsultarPasesAlumno(long numControl)
    {
        // Validar que el alumno existe
        var alumno = await this.alumnosRepository.ObtenerAlumnoPorNumeroDeControl(numControl);
        if (alumno == null)
        {
            return NotFound($"No existe un alumno con número de control = {numControl}");
        }

        var pases = await this.pasesSalidaRepository.ListarPasesAlumno(numControl);
        return Ok(pases);
    }

    // Operación 2: GET /pases-salida/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> ConsultarPase(string id)
    {
        var pase = await this.pasesSalidaRepository.Consultar(ObjectId.Parse(id));
        if (pase == null)
        {
            return NotFound($"No existe un pase de salida con el id = {id}");
        }

        return Ok(pase);
    }

    // Operación 3: DELETE /pases-salida/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarPase(string id)
    {
        await this.pasesSalidaRepository.EliminarPase(ObjectId.Parse(id));
        return NoContent();
    }

    // Operación 4: POST /pases-salida
    [HttpPost]
    public async Task<IActionResult> CrearPase(PaseSalida pase)
    {
        // Validar que el alumno existe
        var alumno = await this.alumnosRepository.ObtenerAlumnoPorNumeroDeControl(pase.NumControl);
        if (alumno == null)
        {
            return NotFound($"No existe un alumno con número de control = {pase.NumControl}");
        }

        // Datos que se toman del alumno
        pase.Carrera = alumno.Carrera;
        pase.Grupo = alumno.Grupo;
        pase.Semestre = alumno.Semestre;

        await this.pasesSalidaRepository.InsertarPase(pase);

        return CreatedAtAction(nameof(ConsultarPase),
            new { id = pase.Id.ToString() },
            new { id = pase.Id.ToString() });
    }

    // Operación 5: PATCH /pases-salida/{id}
    [HttpPatch("{id}")]
    public async Task<IActionResult> ModificarPase(string id, PaseSalidaModificar info)
    {
        var objectId = ObjectId.Parse(id);

        var pase = await this.pasesSalidaRepository.Consultar(objectId);
        if (pase == null)
        {
            return NotFound($"No existe un pase de salida con el id = {id}");
        }

        // El repositorio recibe un PaseSalida con el Id y los campos a modificar
        var paseModificado = new PaseSalida
        {
            Id = objectId,
            Fecha = info.Fecha,
            Telefono = info.Telefono,
            NombreTutor = info.NombreTutor,
            Parentesco = info.Parentesco,
            Motivo = info.Motivo,
            Comentarios = info.Comentarios
        };
        await this.pasesSalidaRepository.ModificarPase(paseModificado);

        return NoContent();
    }
}