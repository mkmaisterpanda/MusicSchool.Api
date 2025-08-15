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
    public class AlumnosController : ControllerBase
    {
        private readonly DapperContext _ctx;
        public AlumnosController(DapperContext ctx)
        {
			_ctx = ctx;
		}

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Alumno>>> GetAll()
        {
            using var con = _ctx.CreateConnection();
            var data = await con.QueryAsync<Alumno>("sp_Alumno_GetAll", commandType: CommandType.StoredProcedure);
            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Alumno>> GetById(int id)
        {
            using var con = _ctx.CreateConnection();
            var item = await con.QueryFirstOrDefaultAsync<Alumno>("sp_Alumno_GetById", new { Id = id }, commandType: CommandType.StoredProcedure);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
		public async Task<ActionResult> Create(AlumnoCreateDto dto)
		{
			using var con = _ctx.CreateConnection();

			var dup = await con.ExecuteScalarAsync<int>(
				"SELECT COUNT(1) FROM dbo.Alumnos WHERE Identificacion=@Ident",
				new { Ident = dto.Identificacion });
			if (dup > 0) return Conflict("Ya existe un alumno con esa identificación.");


			var id = await con.ExecuteScalarAsync<int>(
				"sp_Alumno_Create",
				new { dto.Nombre, dto.Apellido, dto.FechaNacimiento, dto.Identificacion, dto.EscuelaId },
				commandType: CommandType.StoredProcedure);

			return CreatedAtAction(nameof(GetById), new { id }, new { id });
		}

		[HttpPut("{id:int}")]
		public async Task<ActionResult> Update(int id, AlumnoUpdateDto dto)
		{
			using var con = _ctx.CreateConnection();

			var existe = await con.ExecuteScalarAsync<int>(
				"SELECT COUNT(1) FROM dbo.Alumnos WHERE Id=@Id", new { Id = id });
			if (existe == 0) return NotFound();

			var affected = await con.ExecuteScalarAsync<int>(
				"sp_Alumno_Update",
				new { Id = id, dto.Nombre, dto.Apellido, dto.FechaNacimiento, dto.Identificacion, dto.EscuelaId },
				commandType: CommandType.StoredProcedure);
			return affected == 0 ? NotFound() : NoContent();
		}

		[HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            using var con = _ctx.CreateConnection();
            var affected = await con.ExecuteScalarAsync<int>(
                "sp_Alumno_Delete", new { Id = id }, commandType: CommandType.StoredProcedure);
            return affected == 0 ? NotFound() : NoContent();
        }

        [HttpPost("{id:int}/inscribir/{escuelaId:int}")]
		public async Task<ActionResult> Inscribir(int id, int escuelaId)
		{
			using var con = _ctx.CreateConnection();

			var exAlu = await con.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM dbo.Alumnos WHERE Id=@Id", new { Id = id });
			if (exAlu == 0) return NotFound($"El alumno {id} no existe.");

			var affected = await con.ExecuteScalarAsync<int>(
				"sp_Alumno_InscribirEscuela", new { AlumnoId = id, EscuelaId = escuelaId }, commandType: CommandType.StoredProcedure);
			return affected == 0 ? NotFound() : NoContent();
		}
	}
}
