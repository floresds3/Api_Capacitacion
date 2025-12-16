using ApiCapacitacion.Dtos;
using ApiCapacitacion.Interfaces;
using ApiCapacitacion.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiCapacitacion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursoController : ControllerBase
    {
        private readonly ICursoRepository _repository;
        public CursoController(ICursoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("ObtenerCursos")]
        public async Task<IActionResult> GetCurso()
        {
            List<Curso> cursos = await _repository.GetCursos();
            return Ok(cursos);
        }

        [HttpGet("ObtenerCursoPorId/{id}")]
        public async Task<IActionResult> GetCurso(int id)
        {
            Curso curso = await _repository.GetCursoById(id);

            if (curso == null)
            {
                return NotFound($"El curso con el id {id} no fue encontrado.");
            }

            return Ok(curso);
        }

        [HttpPost("CrearCurso")]

        public async Task<IActionResult> PostCurso(CreateCursoDtb dtb)
        {
            Curso curso = await _repository.CreateCurso(dtb);
            return CreatedAtAction(nameof(GetCurso), new { id = curso.Idcurso }, curso);
        }

        [HttpDelete("BorrarCurso/{id}")]

        public async Task<IActionResult> DeleteCurso(int id)
        {
            Curso validarCurso = await _repository.GetCursoById(id);

            if (validarCurso == null)
            {
                return NotFound($"El curso con el id {id} no fue encontrado.");
            }


            if (validarCurso.Inscritos > 0)
            {
                return BadRequest($"El curso con id {id} tiene alumnos registrados. No es posible eliminar el curso.");
            }
            else
            {
                Curso curso = await _repository.DeleteCurso(id);
                return Ok(curso);
            }
        }

        [HttpPut("ActualizarCurso")]
        public async Task<IActionResult> UpdateCurso(UpdateCursoDto dto)
        {
            Curso validarCurso = await _repository.GetCursoById(dto.IdCurso);

            if (validarCurso == null)
                return NotFound($"El curso con el id {dto.IdCurso} no fue encontrado.");

            Curso curso = await _repository.UpdateCurso(dto);
            return Ok(curso);

        }
    }
}
