create database MAMUT

use MAMUT

create table PROVEEDOR(
IdProveedor int identity(1,1) primary key,
Nombre varchar(40),
Telefono varchar(30),
Direccion varchar(40),
TipoProv varchar(30)
);
create table ALMACEN(
IdAlmacen int identity(1,1) primary key,
Nombre varchar(40),
Ubicacion varchar(40),
Descripcion varchar(40),
CapacidadMaxKg decimal(10,2) not null default 2500,
OcupadoKg decimal(10,2) not null default 0,
constraint CK_ALMACEN_Capacidad check (CapacidadMaxKg >= 0),
constraint CK_ALMACEN_Ocupado check (OcupadoKg >= 0 and OcupadoKg <= CapacidadMaxKg)
);

create table PERSONAL(
IdPersonal int identity(1,1) primary key,
Nombre varchar(30),
Apellido_Paterno varchar(30),
Apellido_Materno varchar(30),
Cargo varchar(30),
Usuario varchar(30) unique,
Password varchar(40)
);
create table MATERIAL(
IdMaterial int identity(1,1) primary key,
IdProveedor int,
IdPersonal int,
IdAlmacen int null,
TipoMaterial varchar(40),
Estado varchar(30),
CantidadLlantas int not null default 0,
CantidadKg decimal(10,2),
FechaRecep date,
foreign key(IdProveedor) references PROVEEDOR(IdProveedor),
foreign key(IdPersonal) references PERSONAL(IdPersonal),
foreign key(IdAlmacen) references ALMACEN(IdAlmacen),
constraint CK_MATERIAL_Llantas check (CantidadLlantas >= 0),
constraint CK_MATERIAL_Kg check (CantidadKg >= 0)
);
create table LOTE_DE_CAUCHO(
IdLote varchar(10) primary key,
IdAlmacen int,
Calidad varchar(30),
PesoKg decimal(10,2),
CapacidadMaxKg decimal(10,2) not null default 500,
DisponibleKg decimal(10,2) not null default 500,
Estado varchar(10) not null default 'Abierto',
foreign key(IdAlmacen) references ALMACEN(IdAlmacen),
constraint CK_LOTE_Peso check (PesoKg >= 0),
constraint CK_LOTE_Capacidad check (CapacidadMaxKg >= 0),
constraint CK_LOTE_Disponible check (DisponibleKg >= 0 and DisponibleKg <= CapacidadMaxKg),
constraint CK_LOTE_Estado check (Estado in ('Abierto','Cerrado'))
);

create table GENERA(
IdMaterial int,
IdLote varchar(10),
FechaElabo date,
primary key(IdMaterial, IdLote),
foreign key(IdMaterial) references MATERIAL(IdMaterial),
foreign key(IdLote) references LOTE_DE_CAUCHO(IdLote)
);
create table REPORTES(
COD_reporte int identity (1,1) primary key,
IdPersonal int,
usuario varchar (30),
Tipo_de_reporte varchar(30) not null,
nombre_de_reporte varchar(100) not null,
detalle_de_reporte varchar(500)not null,
Fecha date not null,
CONSTRAINT FK_REPORTES_PERSONAL FOREIGN KEY (IdPersonal) REFERENCES PERSONAL(IdPersonal)
);
create table MOVIMIENTO(
IdMovimiento varchar(10) primary key,
IdLote varchar(10) null,
IdMaterial int null,
IdPersonal int,
COD_reporte int null,
CantidadMovida decimal(10,2),
FechaMovimiento datetime,
TipoMovimiento varchar(30),
foreign key(IdLote) references LOTE_DE_CAUCHO(IdLote),
foreign key(IdMaterial) references MATERIAL(IdMaterial),
foreign key(IdPersonal) references PERSONAL(IdPersonal),
foreign key(COD_reporte) references REPORTES(COD_reporte),
constraint CK_MOV_Cantidad check (CantidadMovida >= 0),
constraint CK_MOV_Entidad check (
 (IdLote is not null and IdMaterial is null) or
 (IdLote is null and IdMaterial is not null)
)
);

insert into PROVEEDOR (Nombre, Telefono, Direccion, TipoProv)
values ('Luis Mamani', '71234567', 'Calle 12 de Octubre #10', 'Mecánico'),
('Mario Quispe', '79876543', 'Av. Panorámica #500', 'Mecánico'),
('Llantería El Rápido', '70011223', 'Carretera a Viacha km 4', 'Llantería'),
('Jorge Condori', '72345678', 'Av. 6 de Marzo #890', 'Mecánico'),
('Llantería San José', '73456789', 'Av. Sucre #215', 'Llantería');

insert into ALMACEN (Nombre, Ubicacion, Descripcion, CapacidadMaxKg, OcupadoKg) values
('Almacen Principal', 'Planta Norte', 'Recepcion y acopio de llantas', 2500.00, 850.75),
('Almacen Despacho', 'Planta Sur', 'Lotes listos para distribucion', 2500.00, 205.50),
('Almacen Triturado', 'Planta Norte', 'Caucho triturado en proceso', 2500.00, 250.00),
('Almacen Insumos', 'Planta Central', 'Aditivos y materiales auxiliares', 2500.00, 0.00),
('Almacen Reserva', 'Planta Sur', 'Stock de seguridad de caucho', 2500.00, 190.00);

insert into PERSONAL (Nombre, Apellido_Paterno, Apellido_Materno, Cargo, Usuario, Password) values
('Kevin','choquetarqui','Blanco','tecnico de sistemas','admin','1234'),
('Carlos', 'Mamani', 'Ticona', 'Encargado', 'cmamani', 'clave123'),
('Lucia', 'Quispe', 'Mamani', 'Supervisor', 'lquispe', 'clave456'),
('Diego', 'Flores', 'Choque', 'Operador', 'dflores', 'clave789'),
('Ana', 'Choque', 'Colque', 'Almacenera', 'achoque', 'clave321'),
('Pedro', 'Apaza', 'Gutierrez', 'Operador', 'papaza', 'clave654');

insert into MATERIAL (IdProveedor, IdPersonal, IdAlmacen, TipoMaterial, Estado, CantidadLlantas, CantidadKg, FechaRecep) values
(1, 1, 1, 'Neumatico usado', 'Disponible', 18, 180.00, '2026-11-10'),
(2, 1, 1, 'Neumatico usado', 'Disponible', 14, 140.50, '2026-11-11'),
(3, 4, 1, 'Neumatico usado', 'Disponible', 32, 320.00, '2026-11-12'),
(4, 3, 3, 'Caucho molido', 'En proceso', 0, 95.25, '2026-11-13'),
(5, 4, 1, 'Neumatico usado', 'Disponible', 21, 210.75, '2026-11-14');

insert into LOTE_DE_CAUCHO (IdLote, IdAlmacen, Calidad, PesoKg, CapacidadMaxKg, DisponibleKg, Estado) values
('L1', 1, 'Alta', 150.00, 500.00, 350.00, 'Abierto'),
('L2', 2, 'Media', 120.00, 500.00, 380.00, 'Abierto'),
('L3', 3, 'Alta', 250.00, 500.00, 250.00, 'Abierto'),
('L4', 2, 'Baja', 85.50, 500.00, 414.50, 'Abierto'),
('L5', 5, 'Alta', 190.00, 500.00, 310.00, 'Abierto');

insert into GENERA values (1, 'L1', '2026-11-15'),
(2, 'L2', '2026-11-15'),
(3, 'L3', '2026-11-16'),
(4, 'L4', '2026-11-16'),
(5, 'L5', '2026-11-17');

INSERT INTO REPORTES VALUES
(1,'admin', 'REPORTE DE ERROR DE SISTEMA', 'error al cerrar sesion', 'al cerrar sesion el sistema cierra el programa', '2026-11-11'),
(1,'admin', 'REPORTE DE ERROR DE SISTEMA', 'Error al cerrar sesion', 'Al cerrar sesion el sistema cierra el programa de forma inesperada.', '2026-11-11'),
(1,'admin', 'REPORTE DE ERROR DE SISTEMA', 'Fallo de conexion a BD', 'Se perdio la conexion con SQL Server al intentar guardar los cambios.', '2026-11-12'),
(2,'jperez', 'REPORTE DE ERROR DE SISTEMA', 'Tiempo de espera agotado', 'La consulta de inventario tardo demasiado y arrojo un error de tiempo de espera agotado.', '2026-11-13'),
(3,'mlopez', 'REPORTE DE MATERIAL', 'Stock bajo de materia prima', 'El material seleccionado esta por debajo del stock minimo permitido en almacen.', '2026-11-12'),
(1,'jperez', 'REPORTE DE MATERIAL', 'Diferencia en conteo fisico', 'Se detecto una diferencia entre el stock del sistema y el conteo fisico realizado.', '2026-11-14'),
(2,'mlopez', 'REPORTE DE MATERIAL', 'Material proximo a vencer', 'Existen unidades de material que requieren revision por proximidad a fecha de vencimiento.', '2026-11-15'),
(5,'rgarcia', 'REPORTE DE LOTE', 'Observacion en lote de caucho', 'El lote de caucho registro variacion en la inspeccion de calidad inicial.', '2026-11-13'),
(5,'rgarcia', 'REPORTE DE LOTE', 'Lote retenido en almacen', 'El lote quedo retenido temporalmente hasta confirmar resultados de control de calidad.', '2026-11-16'),
(2,'jperez', 'REPORTE DE LOTE', 'Cierre de produccion de lote', 'Se completo el registro y cierre del lote en el sistema sin incidencias.', '2026-11-17'),
(2,'cmendoza', 'REPORTE DE PROVEEDOR', 'Retraso en entrega de pedido', 'El proveedor entrego el pedido fuera de la fecha acordada en la orden de compra.', '2026-11-14'),
(1,'cmendoza', 'REPORTE DE PROVEEDOR', 'Incidencia en factura o guia', 'La guia de remision no coincide con las cantidades facturadas por el proveedor.', '2026-11-16'),
(1,'admin', 'REPORTE DE PROVEEDOR', 'Actualizacion de datos de proveedor', 'Se actualizaron datos de contacto y condiciones comerciales del proveedor.', '2026-11-18');

insert into MOVIMIENTO (IdMovimiento, IdLote, IdMaterial, IdPersonal, COD_reporte, CantidadMovida, FechaMovimiento, TipoMovimiento) values
('MO1', 'L1', NULL, 2, NULL, 75.00, '2026-11-17 09:30:00', 'Salida'),
('MO2', 'L2', NULL, 2, NULL, 50.00, '2026-11-17 11:00:00', 'Traslado'),
('MO3', NULL, 3, 1, NULL, 100.00, '2026-11-18 08:45:00', 'Ingreso'),
('MO4', 'L4', NULL, 4, NULL, 40.50, '2026-11-18 15:20:00', 'Salida'),
('MO5', 'L5', NULL, 2, NULL, 90.00, '2026-11-19 10:10:00', 'Traslado');

select * from PROVEEDOR
select * from ALMACEN
select * from PERSONAL
select * from MATERIAL
select * from LOTE_DE_CAUCHO
select * from GENERA
select * from MOVIMIENTO
select * from REPORTES

SELECT COUNT(*) AS TotalReportes FROM REPORTES WHERE COD_reporte = 13;

SELECT @@SERVERNAME AS NombreServidor;

UPDATE REPORTES SET nombre_de_reporte = 'Error al abrir gestion de material', detalle_de_reporte = 'Al intentar abrir la getsion de material no se abre la ventana que deberia y solo se queda en el menu inicial' where COD_reporte = 1;

select * from REPORTES where Tipo_de_reporte = 'REPORTE DE LOTE'
SELECT * FROM REPORTES ORDER BY COD_reporte desc
