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
    public class EscuelasController : ControllerBase
    {
        private readonly DapperContext _ctx;
        public EscuelasController(DapperContext ctx) => _ctx = ctx;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Escuela>>> GetAll()
        {
            using var con = _ctx.CreateConnection();
            var data = await con.QueryAsync<Escuela>("sp_Escuela_GetAll", commandType: CommandType.StoredProcedure);
            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Escuela>> GetById(int id)
        {
            using var con = _ctx.CreateConnection();
            var item = await con.QueryFirstOrDefaultAsync<Escuela>("sp_Escuela_GetById", new { Id = id }, commandType: CommandType.StoredProcedure);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
		public async Task<ActionResult> Create(EscuelaCreateDto dto)
		{
			using var con = _ctx.CreateConnection();

			// Validar codigo único
			var existeCodigo = await con.ExecuteScalarAsync<int>(
				"SELECT COUNT(1) FROM dbo.Escuelas WHERE Codigo = @Codigo",
				new { dto.Codigo });
			if (existeCodigo > 0) return Conflict("El código de escuela ya existe.");

			var id = await con.ExecuteScalarAsync<int>(
				"sp_Escuela_Create",
				new { dto.Nombre, dto.Descripcion, dto.Codigo },
				commandType: CommandType.StoredProcedure);

			return CreatedAtAction(nameof(GetById), new { id }, new { id });
		}

		[HttpPut("{id:int}")]
		public async Task<ActionResult> Update(int id, EscuelaUpdateDto dto)
		{
			using var con = _ctx.CreateConnection();

			var existe = await con.ExecuteScalarAsync<int>(
				"SELECT COUNT(1) FROM dbo.Escuelas WHERE Id=@Id", new { Id = id });
			if (existe == 0) return NotFound();
			
			var affected = await con.ExecuteScalarAsync<int>(
				"sp_Escuela_Update",
				new { Id = id, dto.Nombre, dto.Descripcion, dto.Codigo },
				commandType: CommandType.StoredProcedure);

			return affected == 0 ? NotFound() : NoContent();
		}

		[HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            using var con = _ctx.CreateConnection();
            var affected = await con.ExecuteScalarAsync<int>(
                "sp_Escuela_Delete", new { Id = id }, commandType: CommandType.StoredProcedure);
            return affected == 0 ? NotFound() : NoContent();
        }
    }
}
