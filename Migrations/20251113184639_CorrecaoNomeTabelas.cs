using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Consultorio.Migrations
{
    /// <inheritdoc />
    public partial class CorrecaoNomeTabelas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Consultas_Especialidades_EspecialidadeId",
                table: "Consultas");

            migrationBuilder.DropForeignKey(
                name: "FK_Consultas_Pacientes_PacienteId",
                table: "Consultas");

            migrationBuilder.DropForeignKey(
                name: "FK_Consultas_Profissionais_ProfissionalId",
                table: "Consultas");

            migrationBuilder.DropForeignKey(
                name: "FK_EspecialidadeProfissional_Especialidades_EspecialidadesId",
                table: "EspecialidadeProfissional");

            migrationBuilder.DropForeignKey(
                name: "FK_EspecialidadeProfissional_Profissionais_ProfissionaisId",
                table: "EspecialidadeProfissional");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Profissionais",
                table: "Profissionais");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Pacientes",
                table: "Pacientes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Especialidades",
                table: "Especialidades");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Consultas",
                table: "Consultas");

            migrationBuilder.RenameTable(
                name: "Profissionais",
                newName: "tb_profissional");

            migrationBuilder.RenameTable(
                name: "Pacientes",
                newName: "tb_paciente");

            migrationBuilder.RenameTable(
                name: "Especialidades",
                newName: "tb_especialidade");

            migrationBuilder.RenameTable(
                name: "Consultas",
                newName: "tb_consulta");

            migrationBuilder.RenameIndex(
                name: "IX_Consultas_ProfissionalId",
                table: "tb_consulta",
                newName: "IX_tb_consulta_ProfissionalId");

            migrationBuilder.RenameIndex(
                name: "IX_Consultas_PacienteId",
                table: "tb_consulta",
                newName: "IX_tb_consulta_PacienteId");

            migrationBuilder.RenameIndex(
                name: "IX_Consultas_EspecialidadeId",
                table: "tb_consulta",
                newName: "IX_tb_consulta_EspecialidadeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tb_profissional",
                table: "tb_profissional",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tb_paciente",
                table: "tb_paciente",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tb_especialidade",
                table: "tb_especialidade",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tb_consulta",
                table: "tb_consulta",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_EspecialidadeProfissional_tb_especialidade_EspecialidadesId",
                table: "EspecialidadeProfissional",
                column: "EspecialidadesId",
                principalTable: "tb_especialidade",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EspecialidadeProfissional_tb_profissional_ProfissionaisId",
                table: "EspecialidadeProfissional",
                column: "ProfissionaisId",
                principalTable: "tb_profissional",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_consulta_tb_especialidade_EspecialidadeId",
                table: "tb_consulta",
                column: "EspecialidadeId",
                principalTable: "tb_especialidade",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_consulta_tb_paciente_PacienteId",
                table: "tb_consulta",
                column: "PacienteId",
                principalTable: "tb_paciente",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_consulta_tb_profissional_ProfissionalId",
                table: "tb_consulta",
                column: "ProfissionalId",
                principalTable: "tb_profissional",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EspecialidadeProfissional_tb_especialidade_EspecialidadesId",
                table: "EspecialidadeProfissional");

            migrationBuilder.DropForeignKey(
                name: "FK_EspecialidadeProfissional_tb_profissional_ProfissionaisId",
                table: "EspecialidadeProfissional");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_consulta_tb_especialidade_EspecialidadeId",
                table: "tb_consulta");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_consulta_tb_paciente_PacienteId",
                table: "tb_consulta");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_consulta_tb_profissional_ProfissionalId",
                table: "tb_consulta");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tb_profissional",
                table: "tb_profissional");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tb_paciente",
                table: "tb_paciente");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tb_especialidade",
                table: "tb_especialidade");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tb_consulta",
                table: "tb_consulta");

            migrationBuilder.RenameTable(
                name: "tb_profissional",
                newName: "Profissionais");

            migrationBuilder.RenameTable(
                name: "tb_paciente",
                newName: "Pacientes");

            migrationBuilder.RenameTable(
                name: "tb_especialidade",
                newName: "Especialidades");

            migrationBuilder.RenameTable(
                name: "tb_consulta",
                newName: "Consultas");

            migrationBuilder.RenameIndex(
                name: "IX_tb_consulta_ProfissionalId",
                table: "Consultas",
                newName: "IX_Consultas_ProfissionalId");

            migrationBuilder.RenameIndex(
                name: "IX_tb_consulta_PacienteId",
                table: "Consultas",
                newName: "IX_Consultas_PacienteId");

            migrationBuilder.RenameIndex(
                name: "IX_tb_consulta_EspecialidadeId",
                table: "Consultas",
                newName: "IX_Consultas_EspecialidadeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Profissionais",
                table: "Profissionais",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Pacientes",
                table: "Pacientes",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Especialidades",
                table: "Especialidades",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Consultas",
                table: "Consultas",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_Consultas_Especialidades_EspecialidadeId",
                table: "Consultas",
                column: "EspecialidadeId",
                principalTable: "Especialidades",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Consultas_Pacientes_PacienteId",
                table: "Consultas",
                column: "PacienteId",
                principalTable: "Pacientes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Consultas_Profissionais_ProfissionalId",
                table: "Consultas",
                column: "ProfissionalId",
                principalTable: "Profissionais",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EspecialidadeProfissional_Especialidades_EspecialidadesId",
                table: "EspecialidadeProfissional",
                column: "EspecialidadesId",
                principalTable: "Especialidades",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EspecialidadeProfissional_Profissionais_ProfissionaisId",
                table: "EspecialidadeProfissional",
                column: "ProfissionaisId",
                principalTable: "Profissionais",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
