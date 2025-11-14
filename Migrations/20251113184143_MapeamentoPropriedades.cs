using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Consultorio.Migrations
{
    /// <inheritdoc />
    public partial class MapeamentoPropriedades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Consultas_Especialidade_EspecialidadeId",
                table: "Consultas");

            migrationBuilder.DropForeignKey(
                name: "FK_Consultas_Paciente_PacienteId",
                table: "Consultas");

            migrationBuilder.DropForeignKey(
                name: "FK_Consultas_Profissional_ProfissionalId",
                table: "Consultas");

            migrationBuilder.DropForeignKey(
                name: "FK_EspecialidadeProfissional_Especialidade_EspecialidadesId",
                table: "EspecialidadeProfissional");

            migrationBuilder.DropForeignKey(
                name: "FK_EspecialidadeProfissional_Profissional_ProfissionaisId",
                table: "EspecialidadeProfissional");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Profissional",
                table: "Profissional");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Paciente",
                table: "Paciente");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Especialidade",
                table: "Especialidade");

            migrationBuilder.RenameTable(
                name: "Profissional",
                newName: "Profissionais");

            migrationBuilder.RenameTable(
                name: "Paciente",
                newName: "Pacientes");

            migrationBuilder.RenameTable(
                name: "Especialidade",
                newName: "Especialidades");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Profissionais",
                newName: "nome");

            migrationBuilder.RenameColumn(
                name: "Ativo",
                table: "Profissionais",
                newName: "ativo");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Profissionais",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Pacientes",
                newName: "nome");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Pacientes",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Cpf",
                table: "Pacientes",
                newName: "cpf");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Pacientes",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Celular",
                table: "Pacientes",
                newName: "varchar(100)");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Especialidades",
                newName: "nome");

            migrationBuilder.RenameColumn(
                name: "Ativa",
                table: "Especialidades",
                newName: "ativa");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Especialidades",
                newName: "id");

            migrationBuilder.AlterColumn<string>(
                name: "nome",
                table: "Profissionais",
                type: "varchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<bool>(
                name: "ativo",
                table: "Profissionais",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "nome",
                table: "Pacientes",
                type: "varchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "Pacientes",
                type: "varchar(50)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "cpf",
                table: "Pacientes",
                type: "varchar(11)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<bool>(
                name: "ativa",
                table: "Especialidades",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.RenameTable(
                name: "Profissionais",
                newName: "Profissional");

            migrationBuilder.RenameTable(
                name: "Pacientes",
                newName: "Paciente");

            migrationBuilder.RenameTable(
                name: "Especialidades",
                newName: "Especialidade");

            migrationBuilder.RenameColumn(
                name: "nome",
                table: "Profissional",
                newName: "Nome");

            migrationBuilder.RenameColumn(
                name: "ativo",
                table: "Profissional",
                newName: "Ativo");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Profissional",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "nome",
                table: "Paciente",
                newName: "Nome");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "Paciente",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "cpf",
                table: "Paciente",
                newName: "Cpf");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Paciente",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "varchar(100)",
                table: "Paciente",
                newName: "Celular");

            migrationBuilder.RenameColumn(
                name: "nome",
                table: "Especialidade",
                newName: "Nome");

            migrationBuilder.RenameColumn(
                name: "ativa",
                table: "Especialidade",
                newName: "Ativa");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Especialidade",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Profissional",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)");

            migrationBuilder.AlterColumn<bool>(
                name: "Ativo",
                table: "Profissional",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Paciente",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Paciente",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)");

            migrationBuilder.AlterColumn<string>(
                name: "Cpf",
                table: "Paciente",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(11)");

            migrationBuilder.AlterColumn<bool>(
                name: "Ativa",
                table: "Especialidade",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Profissional",
                table: "Profissional",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Paciente",
                table: "Paciente",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Especialidade",
                table: "Especialidade",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Consultas_Especialidade_EspecialidadeId",
                table: "Consultas",
                column: "EspecialidadeId",
                principalTable: "Especialidade",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Consultas_Paciente_PacienteId",
                table: "Consultas",
                column: "PacienteId",
                principalTable: "Paciente",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Consultas_Profissional_ProfissionalId",
                table: "Consultas",
                column: "ProfissionalId",
                principalTable: "Profissional",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EspecialidadeProfissional_Especialidade_EspecialidadesId",
                table: "EspecialidadeProfissional",
                column: "EspecialidadesId",
                principalTable: "Especialidade",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EspecialidadeProfissional_Profissional_ProfissionaisId",
                table: "EspecialidadeProfissional",
                column: "ProfissionaisId",
                principalTable: "Profissional",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
