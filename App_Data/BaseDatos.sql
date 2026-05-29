CREATE DATABASE DB_PRACTICA_MVC;
GO

USE DB_PRACTICA_MVC;
GO



CREATE TABLE TBLEMPLEADO (
    IdEmpleado    INT IDENTITY(1,1) PRIMARY KEY,
    Nombre        VARCHAR(100) NOT NULL,
    Apellido      VARCHAR(100) NOT NULL,
    Cargo         VARCHAR(100) NOT NULL,
    Salario       DECIMAL(10,2) NOT NULL,
    FechaIngreso  DATE NOT NULL,
    Email         VARCHAR(150) NOT NULL,
    Telefono      VARCHAR(20) NULL,
    Estado        BIT NOT NULL DEFAULT 1
);
GO


CREATE TABLE TBLCLIENTES (
    IdCliente     INT IDENTITY(1,1) PRIMARY KEY,
    Nombre        VARCHAR(100) NOT NULL,
    Apellido      VARCHAR(100) NOT NULL,
    Documento     VARCHAR(20)  NOT NULL UNIQUE,
    Email         VARCHAR(150) NOT NULL,
    Telefono      VARCHAR(20)  NULL,
    Direccion     VARCHAR(250) NULL,
    Ciudad        VARCHAR(100) NULL,
    Estado        BIT NOT NULL DEFAULT 1
);
GO


CREATE TABLE TBLPRODUCTOS (
    IdProducto    INT IDENTITY(1,1) PRIMARY KEY,
    Codigo        VARCHAR(50)   NOT NULL UNIQUE,
    Nombre        VARCHAR(150)  NOT NULL,
    Descripcion   VARCHAR(500)  NULL,
    Precio        DECIMAL(10,2) NOT NULL,
    Stock         INT           NOT NULL DEFAULT 0,
    Categoria     VARCHAR(100)  NULL,
    Estado        BIT NOT NULL DEFAULT 1
);
GO


-- Listar todos
CREATE PROCEDURE SP_LISTAR_EMPLEADOS
AS
BEGIN
    SELECT IdEmpleado, Nombre, Apellido, Cargo, Salario,
           FechaIngreso, Email, Telefono, Estado
    FROM TBLEMPLEADO
    ORDER BY IdEmpleado DESC;
END
GO

-- Obtener por ID
CREATE PROCEDURE SP_OBTENER_EMPLEADO
    @IdEmpleado INT
AS
BEGIN
    SELECT IdEmpleado, Nombre, Apellido, Cargo, Salario,
           FechaIngreso, Email, Telefono, Estado
    FROM TBLEMPLEADO
    WHERE IdEmpleado = @IdEmpleado;
END
GO

-- Insertar
CREATE PROCEDURE SP_INSERTAR_EMPLEADO
    @Nombre       VARCHAR(100),
    @Apellido     VARCHAR(100),
    @Cargo        VARCHAR(100),
    @Salario      DECIMAL(10,2),
    @FechaIngreso DATE,
    @Email        VARCHAR(150),
    @Telefono     VARCHAR(20),
    @Estado       BIT
AS
BEGIN
    INSERT INTO TBLEMPLEADO (Nombre, Apellido, Cargo, Salario, FechaIngreso, Email, Telefono, Estado)
    VALUES (@Nombre, @Apellido, @Cargo, @Salario, @FechaIngreso, @Email, @Telefono, @Estado);
END
GO

-- Actualizar
CREATE PROCEDURE SP_ACTUALIZAR_EMPLEADO
    @IdEmpleado   INT,
    @Nombre       VARCHAR(100),
    @Apellido     VARCHAR(100),
    @Cargo        VARCHAR(100),
    @Salario      DECIMAL(10,2),
    @FechaIngreso DATE,
    @Email        VARCHAR(150),
    @Telefono     VARCHAR(20),
    @Estado       BIT
AS
BEGIN
    UPDATE TBLEMPLEADO
    SET Nombre       = @Nombre,
        Apellido     = @Apellido,
        Cargo        = @Cargo,
        Salario      = @Salario,
        FechaIngreso = @FechaIngreso,
        Email        = @Email,
        Telefono     = @Telefono,
        Estado       = @Estado
    WHERE IdEmpleado = @IdEmpleado;
END
GO

-- Eliminar
CREATE PROCEDURE SP_ELIMINAR_EMPLEADO
    @IdEmpleado INT
AS
BEGIN
    DELETE FROM TBLEMPLEADO WHERE IdEmpleado = @IdEmpleado;
END
GO



CREATE PROCEDURE SP_LISTAR_CLIENTES
AS
BEGIN
    SELECT IdCliente, Nombre, Apellido, Documento, Email, Telefono, Direccion, Ciudad, Estado
    FROM TBLCLIENTES
    ORDER BY IdCliente DESC;
END
GO

CREATE PROCEDURE SP_OBTENER_CLIENTE
    @IdCliente INT
AS
BEGIN
    SELECT IdCliente, Nombre, Apellido, Documento, Email, Telefono, Direccion, Ciudad, Estado
    FROM TBLCLIENTES
    WHERE IdCliente = @IdCliente;
END
GO

CREATE PROCEDURE SP_INSERTAR_CLIENTE
    @Nombre    VARCHAR(100),
    @Apellido  VARCHAR(100),
    @Documento VARCHAR(20),
    @Email     VARCHAR(150),
    @Telefono  VARCHAR(20),
    @Direccion VARCHAR(250),
    @Ciudad    VARCHAR(100),
    @Estado    BIT
AS
BEGIN
    INSERT INTO TBLCLIENTES (Nombre, Apellido, Documento, Email, Telefono, Direccion, Ciudad, Estado)
    VALUES (@Nombre, @Apellido, @Documento, @Email, @Telefono, @Direccion, @Ciudad, @Estado);
END
GO

CREATE PROCEDURE SP_ACTUALIZAR_CLIENTE
    @IdCliente INT,
    @Nombre    VARCHAR(100),
    @Apellido  VARCHAR(100),
    @Documento VARCHAR(20),
    @Email     VARCHAR(150),
    @Telefono  VARCHAR(20),
    @Direccion VARCHAR(250),
    @Ciudad    VARCHAR(100),
    @Estado    BIT
AS
BEGIN
    UPDATE TBLCLIENTES
    SET Nombre    = @Nombre,
        Apellido  = @Apellido,
        Documento = @Documento,
        Email     = @Email,
        Telefono  = @Telefono,
        Direccion = @Direccion,
        Ciudad    = @Ciudad,
        Estado    = @Estado
    WHERE IdCliente = @IdCliente;
END
GO

CREATE PROCEDURE SP_ELIMINAR_CLIENTE
    @IdCliente INT
AS
BEGIN
    DELETE FROM TBLCLIENTES WHERE IdCliente = @IdCliente;
END
GO



CREATE PROCEDURE SP_LISTAR_PRODUCTOS
AS
BEGIN
    SELECT IdProducto, Codigo, Nombre, Descripcion, Precio, Stock, Categoria, Estado
    FROM TBLPRODUCTOS
    ORDER BY IdProducto DESC;
END
GO

CREATE PROCEDURE SP_OBTENER_PRODUCTO
    @IdProducto INT
AS
BEGIN
    SELECT IdProducto, Codigo, Nombre, Descripcion, Precio, Stock, Categoria, Estado
    FROM TBLPRODUCTOS
    WHERE IdProducto = @IdProducto;
END
GO

CREATE PROCEDURE SP_INSERTAR_PRODUCTO
    @Codigo      VARCHAR(50),
    @Nombre      VARCHAR(150),
    @Descripcion VARCHAR(500),
    @Precio      DECIMAL(10,2),
    @Stock       INT,
    @Categoria   VARCHAR(100),
    @Estado      BIT
AS
BEGIN
    INSERT INTO TBLPRODUCTOS (Codigo, Nombre, Descripcion, Precio, Stock, Categoria, Estado)
    VALUES (@Codigo, @Nombre, @Descripcion, @Precio, @Stock, @Categoria, @Estado);
END
GO

CREATE PROCEDURE SP_ACTUALIZAR_PRODUCTO
    @IdProducto  INT,
    @Codigo      VARCHAR(50),
    @Nombre      VARCHAR(150),
    @Descripcion VARCHAR(500),
    @Precio      DECIMAL(10,2),
    @Stock       INT,
    @Categoria   VARCHAR(100),
    @Estado      BIT
AS
BEGIN
    UPDATE TBLPRODUCTOS
    SET Codigo      = @Codigo,
        Nombre      = @Nombre,
        Descripcion = @Descripcion,
        Precio      = @Precio,
        Stock       = @Stock,
        Categoria   = @Categoria,
        Estado      = @Estado
    WHERE IdProducto = @IdProducto;
END
GO

CREATE PROCEDURE SP_ELIMINAR_PRODUCTO
    @IdProducto INT
AS
BEGIN
    DELETE FROM TBLPRODUCTOS WHERE IdProducto = @IdProducto;
END
GO


-- DATOS DE PRUEBA

INSERT INTO TBLEMPLEADO (Nombre,Apellido,Cargo,Salario,FechaIngreso,Email,Telefono,Estado) VALUES
('Carlos','Martínez','Desarrollador',3500000,'2023-01-15','carlos.martinez@empresa.com','3001234567',1),
('Ana','López','Analista',2800000,'2022-06-01','ana.lopez@empresa.com','3009876543',1),
('Pedro','García','Gerente',5500000,'2021-03-10','pedro.garcia@empresa.com','3015551234',1);

INSERT INTO TBLCLIENTES (Nombre,Apellido,Documento,Email,Telefono,Direccion,Ciudad,Estado) VALUES
('María','Rodríguez','1098765432','maria.rodriguez@gmail.com','3101112233','Cra 45 #23-10','Medellín',1),
('Juan','Pérez','1045678901','juan.perez@hotmail.com','3204445566','Calle 80 #12-5','Bogotá',1),
('Laura','Sánchez','1123456789','laura.sanchez@yahoo.com','3307778899','Av 6N #25-30','Cali',1);

INSERT INTO TBLPRODUCTOS (Codigo,Nombre,Descripcion,Precio,Stock,Categoria,Estado) VALUES
('PROD-001','Laptop HP 14"','Laptop Intel Core i5 8GB RAM 256GB SSD',2500000,15,'Tecnología',1),
('PROD-002','Mouse Inalámbrico','Mouse ergonómico 2.4GHz batería recargable',85000,50,'Periféricos',1),
('PROD-003','Teclado Mecánico','Teclado RGB switches azules USB',220000,30,'Periféricos',1);
GO
