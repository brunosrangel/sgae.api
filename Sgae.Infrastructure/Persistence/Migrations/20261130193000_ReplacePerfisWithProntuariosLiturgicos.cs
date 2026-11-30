using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sgae.Infrastructure.Persistence.Migrations;

/// <summary>
/// Migration EF Core que substitui a antiga tabela PerfisConsulentes pela nova estrutura
/// ProntuariosLiturgicos (Prontuário Litúrgico de 8 Jogadas — relação 1:N com Leads).
/// </summary>
public partial class ReplacePerfisWithProntuariosLiturgicos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
            DROP TABLE IF EXISTS ""PerfisConsulentes"" CASCADE;

            CREATE TABLE IF NOT EXISTS ""ProntuariosLiturgicos"" (
                ""Id"" uuid NOT NULL,
                ""LeadId"" uuid NOT NULL,
                ""LeadNome"" character varying(200) NULL,
                ""DataRegistro"" date NOT NULL,
                ""Sacerdote"" character varying(150) NOT NULL DEFAULT 'Sidnei Nogueira',
                ""Jogadas"" jsonb NOT NULL DEFAULT '[]'::jsonb,
                ""InformacoesGerais"" text NOT NULL DEFAULT '',
                ""Tratamentos"" text NOT NULL DEFAULT '',
                ""CriadoEm"" timestamp with time zone NOT NULL DEFAULT NOW(),
                ""AtualizadoEm"" timestamp with time zone NOT NULL DEFAULT NOW(),
                ""CreatedAt"" timestamp with time zone NOT NULL DEFAULT NOW(),
                ""UpdatedAt"" timestamp with time zone NULL,
                ""IsDeleted"" boolean NOT NULL DEFAULT FALSE,
                CONSTRAINT ""PK_ProntuariosLiturgicos"" PRIMARY KEY (""Id""),
                CONSTRAINT ""FK_ProntuariosLiturgicos_Leads_LeadId"" FOREIGN KEY (""LeadId"")
                    REFERENCES ""Leads"" (""Id"") ON DELETE CASCADE
            );

            CREATE INDEX IF NOT EXISTS ""IX_ProntuariosLiturgicos_LeadId""
                ON ""ProntuariosLiturgicos"" (""LeadId"");

            CREATE INDEX IF NOT EXISTS ""IX_ProntuariosLiturgicos_LeadId_DataRegistro_AtualizadoEm""
                ON ""ProntuariosLiturgicos"" (""LeadId"", ""DataRegistro"" DESC, ""AtualizadoEm"" DESC);

            CREATE INDEX IF NOT EXISTS ""IX_ProntuariosLiturgicos_DataRegistro_AtualizadoEm""
                ON ""ProntuariosLiturgicos"" (""DataRegistro"" DESC, ""AtualizadoEm"" DESC);
        ");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
            DROP TABLE IF EXISTS ""ProntuariosLiturgicos"" CASCADE;

            CREATE TABLE IF NOT EXISTS ""PerfisConsulentes"" (
                ""Id"" uuid NOT NULL,
                ""LeadId"" uuid NOT NULL,
                ""Idade"" integer NOT NULL,
                ""FaixaEtaria"" character varying(50) NOT NULL,
                ""Genero"" character varying(50) NOT NULL,
                ""Profissao"" character varying(100) NOT NULL,
                ""Escolaridade"" character varying(100) NOT NULL,
                ""EstadoCivil"" character varying(50) NOT NULL,
                ""CreatedAt"" timestamp with time zone NOT NULL DEFAULT NOW(),
                ""UpdatedAt"" timestamp with time zone NULL,
                ""IsDeleted"" boolean NOT NULL DEFAULT FALSE,
                CONSTRAINT ""PK_PerfisConsulentes"" PRIMARY KEY (""Id""),
                CONSTRAINT ""FK_PerfisConsulentes_Leads_LeadId"" FOREIGN KEY (""LeadId"")
                    REFERENCES ""Leads"" (""Id"") ON DELETE CASCADE
            );

            CREATE UNIQUE INDEX IF NOT EXISTS ""IX_PerfisConsulentes_LeadId""
                ON ""PerfisConsulentes"" (""LeadId"");
        ");
    }
}
