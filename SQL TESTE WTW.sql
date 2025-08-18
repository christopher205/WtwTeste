CREATE DATABASE wtwtarefas


CREATE TABLE dbo.Tarefa
(
    Id INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    Nome NVARCHAR(200) NOT NULL,
    DataCadastro DATETIME NULL,
    Concluida BIT NOT NULL DEFAULT 0
);

CREATE PROCEDURE dbo.post_tarefa

	@Nome VARCHAR(200),
    @Concluida BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Tarefa (Nome, DataCadastro, Concluida)
    VALUES (@Nome, GETDATE(), @Concluida);

    SELECT SCOPE_IDENTITY() AS NovoId;
END;

CREATE PROCEDURE dbo.excluir_tarefa
    @Id INT
AS
BEGIN

    DELETE FROM dbo.Tarefa
    WHERE Id = @Id;
END;

CREATE PROCEDURE dbo.listar_tarefas
AS
BEGIN

    SELECT Id, Nome, DataCadastro, Concluida
    FROM dbo.Tarefa
    ORDER BY DataCadastro DESC;
END;

CREATE PROCEDURE dbo.tarefa_byid
    @Id INT
AS
BEGIN
    
    SELECT Id, Nome, DataCadastro, Concluida
    FROM dbo.Tarefa
    WHERE Id = @Id;
END;

CREATE PROCEDURE dbo.tarefa_atualizarstatus
    @Id INT
    AS
	BEGIN
    UPDATE dbo.Tarefa
    SET Concluida = CASE WHEN Concluida = 1 THEN 0 ELSE 1 END
    WHERE Id = @Id;
END;