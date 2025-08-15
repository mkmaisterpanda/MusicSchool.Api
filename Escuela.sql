/* 1) Crear base de datos */
IF DB_ID('EscuelaDB') IS NULL
    CREATE DATABASE EscuelaDB;
GO
USE EscuelaDB;
GO


CREATE TABLE dbo.Escuelas (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Nombre    NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NULL,
    Codigo    NVARCHAR(50)  NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.Alumnos (
    Id               INT IDENTITY(1,1) PRIMARY KEY,
    Nombre           NVARCHAR(100) NOT NULL,
    Apellido         NVARCHAR(100) NOT NULL,
    FechaNacimiento  DATE NOT NULL,
    Identificacion   NVARCHAR(50) NOT NULL UNIQUE,
    EscuelaId        INT NULL,
    CONSTRAINT FK_Alumnos_Escuelas FOREIGN KEY (EscuelaId)
        REFERENCES dbo.Escuelas(Id) ON DELETE SET NULL
);
GO

CREATE TABLE dbo.Profesores (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    Nombre          NVARCHAR(100) NOT NULL,
    Apellido        NVARCHAR(100) NOT NULL,
    Identificacion  NVARCHAR(50) NOT NULL UNIQUE,
    EscuelaId       INT NOT NULL,
    CONSTRAINT FK_Profesores_Escuelas FOREIGN KEY (EscuelaId)
        REFERENCES dbo.Escuelas(Id) ON DELETE NO ACTION
);
GO

CREATE TABLE dbo.ProfesorAlumno (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    ProfesorId  INT NOT NULL,
    AlumnoId    INT NOT NULL,
    CONSTRAINT UQ_ProfesorAlumno UNIQUE(ProfesorId, AlumnoId),
    CONSTRAINT FK_PA_Profesor FOREIGN KEY (ProfesorId)
        REFERENCES dbo.Profesores(Id) ON DELETE CASCADE,
    CONSTRAINT FK_PA_Alumno FOREIGN KEY (AlumnoId)
        REFERENCES dbo.Alumnos(Id) ON DELETE CASCADE
);
GO


CREATE PROC dbo.sp_Escuela_Create
    @Nombre NVARCHAR(100),
    @Descripcion NVARCHAR(250) = NULL,
    @Codigo NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Escuelas(Nombre, Descripcion, Codigo)
    VALUES(@Nombre, @Descripcion, @Codigo);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO

CREATE PROC dbo.sp_Escuela_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Escuelas WHERE Id = @Id;
END
GO

CREATE PROC dbo.sp_Escuela_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Escuelas ORDER BY Id DESC;
END
GO

CREATE PROC dbo.sp_Escuela_Update
    @Id INT,
    @Nombre NVARCHAR(100),
    @Descripcion NVARCHAR(250) = NULL,
    @Codigo NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Escuelas
       SET Nombre=@Nombre, Descripcion=@Descripcion, Codigo=@Codigo
     WHERE Id=@Id;
    SELECT @@ROWCOUNT AS Affected;
END
GO

CREATE PROC dbo.sp_Escuela_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Escuelas WHERE Id = @Id;
    SELECT @@ROWCOUNT AS Affected;
END
GO

CREATE PROC dbo.sp_Alumno_Create
    @Nombre NVARCHAR(100),
    @Apellido NVARCHAR(100),
    @FechaNacimiento DATE,
    @Identificacion NVARCHAR(50),
    @EscuelaId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Alumnos(Nombre, Apellido, FechaNacimiento, Identificacion, EscuelaId)
    VALUES(@Nombre, @Apellido, @FechaNacimiento, @Identificacion, @EscuelaId);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO

CREATE PROC dbo.sp_Alumno_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Alumnos WHERE Id = @Id;
END
GO

CREATE PROC dbo.sp_Alumno_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Alumnos ORDER BY Id DESC;
END
GO

CREATE PROC dbo.sp_Alumno_Update
    @Id INT,
    @Nombre NVARCHAR(100),
    @Apellido NVARCHAR(100),
    @FechaNacimiento DATE,
    @Identificacion NVARCHAR(50),
    @EscuelaId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Alumnos
       SET Nombre=@Nombre, Apellido=@Apellido, FechaNacimiento=@FechaNacimiento,
           Identificacion=@Identificacion, EscuelaId=@EscuelaId
     WHERE Id=@Id;
    SELECT @@ROWCOUNT AS Affected;
END
GO

CREATE PROC dbo.sp_Alumno_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Alumnos WHERE Id = @Id;
    SELECT @@ROWCOUNT AS Affected;
END
GO

CREATE PROC dbo.sp_Alumno_InscribirEscuela
    @AlumnoId INT,
    @EscuelaId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Alumnos SET EscuelaId = @EscuelaId WHERE Id = @AlumnoId;
    SELECT @@ROWCOUNT AS Affected;
END
GO


CREATE PROC dbo.sp_Profesor_Create
    @Nombre NVARCHAR(100),
    @Apellido NVARCHAR(100),
    @Identificacion NVARCHAR(50),
    @EscuelaId INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Profesores(Nombre, Apellido, Identificacion, EscuelaId)
    VALUES(@Nombre, @Apellido, @Identificacion, @EscuelaId);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO

CREATE PROC dbo.sp_Profesor_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Profesores WHERE Id = @Id;
END
GO

CREATE PROC dbo.sp_Profesor_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Profesores ORDER BY Id DESC;
END
GO

CREATE PROC dbo.sp_Profesor_Update
    @Id INT,
    @Nombre NVARCHAR(100),
    @Apellido NVARCHAR(100),
    @Identificacion NVARCHAR(50),
    @EscuelaId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Profesores
       SET Nombre=@Nombre, Apellido=@Apellido, Identificacion=@Identificacion,
           EscuelaId=@EscuelaId
     WHERE Id=@Id;
    SELECT @@ROWCOUNT AS Affected;
END
GO

CREATE PROC dbo.sp_Profesor_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Profesores WHERE Id = @Id;
    SELECT @@ROWCOUNT AS Affected;
END
GO


CREATE PROC dbo.sp_ProfesorAlumno_Asignar
    @ProfesorId INT,
    @AlumnoId INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM dbo.ProfesorAlumno WHERE ProfesorId=@ProfesorId AND AlumnoId=@AlumnoId)
    BEGIN
        INSERT INTO dbo.ProfesorAlumno(ProfesorId, AlumnoId) VALUES(@ProfesorId, @AlumnoId);
    END
    SELECT 1 AS Ok;
END
GO

CREATE PROC dbo.sp_ProfesorAlumno_Desasignar
    @ProfesorId INT,
    @AlumnoId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.ProfesorAlumno WHERE ProfesorId=@ProfesorId AND AlumnoId=@AlumnoId;
    SELECT @@ROWCOUNT AS Affected;
END
GO

CREATE PROC dbo.sp_Consulta_AlumnosPorProfesor
    @ProfesorId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.Id AS AlumnoId, a.Nombre, a.Apellido, a.FechaNacimiento, a.Identificacion,
           a.EscuelaId, e.Nombre AS EscuelaNombre
    FROM dbo.ProfesorAlumno pa
    INNER JOIN dbo.Alumnos a ON pa.AlumnoId = a.Id
    LEFT JOIN dbo.Escuelas e ON a.EscuelaId = e.Id
    WHERE pa.ProfesorId = @ProfesorId
    ORDER BY a.Apellido, a.Nombre;
END
GO

CREATE PROC dbo.sp_Consulta_EscuelaYAlumnosPorProfesor
    @ProfesorId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT e.*
    FROM dbo.Profesores p
    INNER JOIN dbo.Escuelas e ON p.EscuelaId = e.Id
    WHERE p.Id = @ProfesorId;   -- 1er result set: escuela del profesor

    SELECT a.*
    FROM dbo.ProfesorAlumno pa
    INNER JOIN dbo.Alumnos a ON pa.AlumnoId = a.Id
    WHERE pa.ProfesorId = @ProfesorId    -- 2do result set: alumnos
    ORDER BY a.Apellido, a.Nombre;
END
GO
