using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using MusicSchool.Api.Data;
using MusicSchool.Api.Dtos;
using MusicSchool.Api.Models;

namespace MusicSchool.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfesoresController : ControllerBase
    {
        private readonly DapperContext _ctx;
        public ProfesoresController(DapperContext ctx) => _ctx = ctx;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Profesor>>> GetAll()
        {
            using var con = _ctx.CreateConnection();
            var data = await con.QueryAsync<Profesor>("sp_Profesor_GetAll", commandType: CommandType.StoredProcedure);
            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Profesor>> GetById(int id)
        {
            using var con = _ctx.CreateConnection();
            var item = await con.QueryFirstOrDefaultAsync<Profesor>("sp_Profesor_GetById", new { Id = id }, commandType: CommandType.StoredProcedure);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]

		[HttpPost]
		public async Task<ActionResult> Create(ProfesorCreateDto dto)
		{
			using var con = _ctx.CreateConnection();

			var existeEscuela = await con.ExecuteScalarAsync<int>(
				"SELECT COUNT(1) FROM dbo.Escuelas WHERE Id = @Id",
				new { Id = dto.EscuelaId });

			if (existeEscuela == 0)
				return NotFound($"La escuela con Id={dto.EscuelaId} no existe.");

			var id = await con.ExecuteScalarAsync<int>(
				"sp_Profesor_Create",
				new { dto.Nombre, dto.Apellido, dto.Identificacion, dto.EscuelaId },
				commandType: CommandType.StoredProcedure);

			return CreatedAtAction(nameof(GetById), new { id }, new { id });
		}

		[HttpPut("{id:int}")]
		public async Task<ActionResult> Update(int id, ProfesorUpdateDto dto)
		{
			using var con = _ctx.CreateConnection();

			var exPro = await con.ExecuteScalarAsync<int>(
				"SELECT COUNT(1) FROM dbo.Profesores WHERE Id=@Id", new { Id = id });
			if (exPro == 0) return NotFound();

			var affected = await con.ExecuteScalarAsync<int>(
				"sp_Profesor_Update",
				new { Id = id, dto.Nombre, dto.Apellido, dto.Identificacion, dto.EscuelaId },
				commandType: CommandType.StoredProcedure);
			return affected == 0 ? NotFound() : NoContent();
		}

		[HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            using var con = _ctx.CreateConnection();
            var affected = await con.ExecuteScalarAsync<int>(
                "sp_Profesor_Delete", new { Id = id }, commandType: CommandType.StoredProcedure);
            return affected == 0 ? NotFound() : NoContent();
        }

        [HttpPost("{id:int}/asignar-alumnos")]
        public async Task<ActionResult> AsignarAlumnos(int id, AsignarAlumnosRequest req)
        {
            using var con = _ctx.CreateConnection();
            foreach (var alumnoId in req.AlumnoIds.Distinct())
            {
                await con.ExecuteAsync("sp_ProfesorAlumno_Asignar",
                    new { ProfesorId = id, AlumnoId = alumnoId },
                    commandType: CommandType.StoredProcedure);
            }
            return NoContent();
        }

        [HttpDelete("{id:int}/desasignar/{alumnoId:int}")]
        public async Task<ActionResult> Desasignar(int id, int alumnoId)
        {
            using var con = _ctx.CreateConnection();
            var affected = await con.ExecuteScalarAsync<int>("sp_ProfesorAlumno_Desasignar",
                new { ProfesorId = id, AlumnoId = alumnoId }, commandType: CommandType.StoredProcedure);
            return affected == 0 ? NotFound() : NoContent();
        }

        [HttpGet("{id:int}/alumnos")]
		public async Task<ActionResult<IEnumerable<AlumnoWithEscuelaDto>>> AlumnosPorProfesor(int id)
		{
			using var con = _ctx.CreateConnection();

			var exPro = await con.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM dbo.Profesores WHERE Id=@Id", new { Id = id });
			if (exPro == 0) return NotFound();

			var data = await con.QueryAsync<AlumnoWithEscuelaDto>(
				"sp_Consulta_AlumnosPorProfesor",
				new { ProfesorId = id },
				commandType: CommandType.StoredProcedure);
			return Ok(data);
		}

		[HttpGet("{id:int}/escuela-y-alumnos")]
        public async Task<ActionResult> EscuelaYAlumnos(int id)
        {
            using var con = _ctx.CreateConnection();

            using var multi = await con.QueryMultipleAsync(
                "sp_Consulta_EscuelaYAlumnosPorProfesor",
                new { ProfesorId = id }, commandType: CommandType.StoredProcedure);
            var escuela = await multi.ReadFirstOrDefaultAsync<Escuela>();
            var alumnos = (await multi.ReadAsync<Alumno>()).ToList();
            return Ok(new { Escuela = escuela, Alumnos = alumnos });
        }
    }
}
