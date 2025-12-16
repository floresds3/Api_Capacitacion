using ApiCapacitacion.Dtos;
using ApiCapacitacion.Interfaces;
using ApiCapacitacion.Models;
using Npgsql;
using System.Reflection.Metadata.Ecma335;

namespace ApiCapacitacion.Repositoris
{
    public class CursoRepository : ICursoRepository
    {
        private readonly Postgressqlconfiguration _sqlConfiguration;

        public CursoRepository(Postgressqlconfiguration sqlConection)
            => _sqlConfiguration = sqlConection;

        private string GetConnection()
            => _sqlConfiguration.GetConnection();

        public async Task<Curso> CreateCurso(CreateCursoDtb dtb)
        {
            Curso curso = null;
            string query = "SELECT * FROM FUN_CREATE_CURSO(@nombre, @cupo, @inscritos)";
            string connectionString = GetConnection();

            using (var cn = new NpgsqlConnection(connectionString))
            {
                await cn.OpenAsync();
                var cmd = new NpgsqlCommand(query, cn);

                cmd.Parameters.AddWithValue("nombre", dtb.Nombre);
                cmd.Parameters.AddWithValue("cupo", dtb.CupoMaximo);
                cmd.Parameters.AddWithValue("inscritos", dtb.Inscritos);

                using (var rd = await cmd.ExecuteReaderAsync())
                {
                    if (rd.Read())
                    {
                        curso = new Curso()
                        {
                            Idcurso = rd.GetInt32(rd.GetOrdinal("idCurso")),
                            Nombre = rd.GetString(rd.GetOrdinal("Nombre")),
                            CupoMaximo = rd.GetInt32(rd.GetOrdinal("cupoMaximo")),
                            Inscritos = rd.GetInt32(rd.GetOrdinal("Inscritos"))
                        };
                    }
                }
            }

            return curso;
        }

        public async Task<Curso> GetCursoById(int id)
        {
            Curso curso = null;
            string query = "SELECT * FROM FUN_GET_CURSO_BY_ID(@id)";
            string connectionString = GetConnection();

            using (var cn = new NpgsqlConnection(connectionString))
            {
                await cn.OpenAsync();
                var cmd = new NpgsqlCommand(query, cn);

                cmd.Parameters.AddWithValue("id", id);

                using (var rd = await cmd.ExecuteReaderAsync())
                {
                    if (rd.Read())
                    {
                        curso = new Curso
                        {
                            Idcurso = rd.GetInt32(rd.GetOrdinal("idCurso")),
                            Nombre = rd.GetString(rd.GetOrdinal("Nombre")),
                            CupoMaximo = rd.GetInt32(rd.GetOrdinal("cupoMaximo")),
                            Inscritos = rd.GetInt32(rd.GetOrdinal("Inscritos"))
                        };
                    }

                }
            }

            return curso;
        }

        public async Task<List<Curso>> GetCursos()
        {
            List<Curso> cursos = [];
            string query = "SELECT * FROM FUN_GET_CURSOS()";
            string connectionString = GetConnection();

            using (var cn = new NpgsqlConnection(connectionString))
            {
                await cn.OpenAsync();
                var cmd = new NpgsqlCommand(query, cn);

                using (var rd = await cmd.ExecuteReaderAsync())
                {
                    while (rd.Read())
                    {
                        cursos.Add(
                            new Curso
                            {
                                Idcurso = rd.GetInt32(rd.GetOrdinal("idCurso")),
                                Nombre = rd.GetString(rd.GetOrdinal("Nombre")),
                                CupoMaximo = rd.GetInt32(rd.GetOrdinal("cupoMaximo")),
                                Inscritos = rd.GetInt32(rd.GetOrdinal("Inscritos"))
                            }

                        );
                    }
                }
            }
            return cursos;
        }


        public async Task<Curso> UpdateCurso(UpdateCursoDto dto)
        {
            Curso curso = null;
            string query = "SELECT * FROM FUN_UPDATE_CURSO(@id, @nombre, @cupo, @inscritos)";
            string connectionString = GetConnection();

            using (var cn = new NpgsqlConnection(connectionString))
            {
                await cn.OpenAsync();
                var cmd = new NpgsqlCommand(query, cn);

                cmd.Parameters.AddWithValue("id", dto.IdCurso);
                cmd.Parameters.AddWithValue("nombre", dto.Nombre);
                cmd.Parameters.AddWithValue("cupo", dto.CupoMaximo);
                cmd.Parameters.AddWithValue("inscritos", dto.Inscritos);

                using (var rd = await cmd.ExecuteReaderAsync())
                {
                    if (rd.Read())
                    {
                        curso = new Curso()
                        {
                            Idcurso = rd.GetInt32(rd.GetOrdinal("idCurso")),
                            Nombre = rd.GetString(rd.GetOrdinal("Nombre")),
                            CupoMaximo = rd.GetInt32(rd.GetOrdinal("cupoMaximo")),
                            Inscritos = rd.GetInt32(rd.GetOrdinal("Inscritos"))
                        };
                    }
                }
            }

            return curso;
        }

        public async Task<Curso> DeleteCurso(int id)
        {
            Curso curso = null;
            string query = "SELECT * FROM FUN_DELETE_CURSO(@id)";
            string connectionString = GetConnection();

            using (var cn = new NpgsqlConnection(connectionString))
            {
                await cn.OpenAsync();
                var cmd = new NpgsqlCommand(query, cn);

                cmd.Parameters.AddWithValue("id", id);

                using (var rd = await cmd.ExecuteReaderAsync())
                {
                    if (rd.Read())
                    {
                        curso = new Curso
                        {
                            Idcurso = rd.GetInt32(rd.GetOrdinal("idCurso")),
                            Nombre = rd.GetString(rd.GetOrdinal("Nombre")),
                            CupoMaximo = rd.GetInt32(rd.GetOrdinal("cupoMaximo")),
                            Inscritos = rd.GetInt32(rd.GetOrdinal("Inscritos"))
                        };
                    }

                }
            }

            return curso;
        }
    }
}
