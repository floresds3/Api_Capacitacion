using ApiCapacitacion.Dtos;
using ApiCapacitacion.Models;

namespace ApiCapacitacion.Interfaces
{
    public interface ICursoRepository
    {
        Task<List<Curso>> GetCursos();
        Task<Curso> GetCursoById(int id);
        Task<Curso> CreateCurso(CreateCursoDtb curso);
        Task<Curso> UpdateCurso(UpdateCursoDto curso);
        Task<Curso> DeleteCurso(int id);
    }
}
