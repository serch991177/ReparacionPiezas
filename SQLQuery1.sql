CREATE DATABASE ReparacionPiezasDB;
GO

USE ReparacionPiezasDB;
GO

-- Tabla de usuarios del sistema.
-- Aquí guardamos tanto usuarios normales como administradores.
CREATE TABLE Usuarios (
    id_usuario INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    celular VARCHAR(20),
    usuario VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(100) NOT NULL,
    rol VARCHAR(20) NOT NULL CHECK (rol IN ('Administrador', 'Usuario')),
    activo BIT NOT NULL DEFAULT 1,
    fecha_registro DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Tabla de materiales disponibles para reparación.
CREATE TABLE Materiales (
    id_material INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    descripcion VARCHAR(200),
    precio_base DECIMAL(10,2) NOT NULL DEFAULT 0,
    stock INT NOT NULL DEFAULT 0,
    activo BIT NOT NULL DEFAULT 1
);
GO

-- Tabla principal de órdenes de reparación.
CREATE TABLE OrdenesReparacion (
    id_orden INT IDENTITY(1,1) PRIMARY KEY,
    id_usuario INT NOT NULL,
    id_material INT NOT NULL,
    nombre_pieza VARCHAR(100) NOT NULL,
    descripcion_pieza VARCHAR(300) NOT NULL,
    ruta_imagen VARCHAR(300),
    estado_orden VARCHAR(50) NOT NULL DEFAULT 'Enviada',
    estado_pieza VARCHAR(50) NOT NULL DEFAULT 'Pendiente de revisión',
    fecha_creacion DATETIME NOT NULL DEFAULT GETDATE(),
    fecha_actualizacion DATETIME NULL,

    CONSTRAINT FK_Ordenes_Usuarios
    FOREIGN KEY (id_usuario) REFERENCES Usuarios(id_usuario),

    CONSTRAINT FK_Ordenes_Materiales
    FOREIGN KEY (id_material) REFERENCES Materiales(id_material)
);
GO

-- Tabla de presupuestos enviados por el administrador.
CREATE TABLE Presupuestos (
    id_presupuesto INT IDENTITY(1,1) PRIMARY KEY,
    id_orden INT NOT NULL,
    monto DECIMAL(10,2) NOT NULL,
    detalle VARCHAR(300) NOT NULL,
    estado_presupuesto VARCHAR(30) NOT NULL DEFAULT 'Enviado',
    fecha_envio DATETIME NOT NULL DEFAULT GETDATE(),
    fecha_respuesta DATETIME NULL,

    CONSTRAINT FK_Presupuestos_Ordenes
    FOREIGN KEY (id_orden) REFERENCES OrdenesReparacion(id_orden)
);
GO

-- Tabla para pagos por QR o pago en tienda.
CREATE TABLE Pagos (
    id_pago INT IDENTITY(1,1) PRIMARY KEY,
    id_orden INT NOT NULL,
    id_presupuesto INT NOT NULL,
    metodo_pago VARCHAR(50) NOT NULL,
    estado_pago VARCHAR(50) NOT NULL DEFAULT 'Pendiente',
    observacion VARCHAR(300),
    fecha_pago DATETIME NULL,

    CONSTRAINT FK_Pagos_Ordenes
    FOREIGN KEY (id_orden) REFERENCES OrdenesReparacion(id_orden),

    CONSTRAINT FK_Pagos_Presupuestos
    FOREIGN KEY (id_presupuesto) REFERENCES Presupuestos(id_presupuesto)
);
GO

-- Historial general de las órdenes.
-- Aquí guardamos cada cambio importante.
CREATE TABLE HistorialOrdenes (
    id_historial INT IDENTITY(1,1) PRIMARY KEY,
    id_orden INT NOT NULL,
    accion VARCHAR(100) NOT NULL,
    descripcion VARCHAR(300),
    fecha DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_HistorialOrdenes_Ordenes
    FOREIGN KEY (id_orden) REFERENCES OrdenesReparacion(id_orden)
);
GO

-- Historial de usuarios.
-- Sirve para registrar acciones como registro, login, aprobación, etc.
CREATE TABLE HistorialUsuarios (
    id_historial_usuario INT IDENTITY(1,1) PRIMARY KEY,
    id_usuario INT NOT NULL,
    accion VARCHAR(100) NOT NULL,
    descripcion VARCHAR(300),
    fecha DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_HistorialUsuarios_Usuarios
    FOREIGN KEY (id_usuario) REFERENCES Usuarios(id_usuario)
);
GO

-- Datos iniciales.

INSERT INTO Usuarios (nombre, celular, usuario, password, rol)
VALUES ('Administrador Principal', '70000000', 'admin', '123456', 'Administrador');

INSERT INTO Materiales (nombre, descripcion, precio_base, stock)
VALUES 
('Tela normal', 'Tela básica para reparación simple', 30, 20),
('Cuero sintético', 'Material resistente tipo cuero', 80, 15),
('Espuma', 'Espuma para relleno de piezas', 25, 30),
('Hilo reforzado', 'Hilo especial para costura resistente', 15, 50);
GO