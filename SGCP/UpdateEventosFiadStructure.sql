-- Script para actualizar la estructura de la tabla EventosFIAD
-- Nuevos campos: FechaInicio, FechaFin (en lugar de FechaEvento, DiaInicio, DiaFin)
-- Eliminar: HoraFin, TipoEvento
-- Mantener: IdEvento, IdPeriodo, NombreEvento, HoraInicio

USE SGCP_DB;
GO

-- Agregar las nuevas columnas temporalmente
ALTER TABLE EventosFIAD
ADD FechaInicio DATETIME2 NULL,
    FechaFin DATETIME2 NULL;
GO

-- Migrar los datos existentes (usar FechaEvento como base)
UPDATE EventosFIAD
SET FechaInicio = FechaEvento,
    FechaFin = ISNULL(DiaFin, FechaEvento);
GO

-- Hacer las nuevas columnas NOT NULL
ALTER TABLE EventosFIAD
ALTER COLUMN FechaInicio DATETIME2 NOT NULL;
GO

ALTER TABLE EventosFIAD
ALTER COLUMN FechaFin DATETIME2 NOT NULL;
GO

-- Eliminar las columnas antiguas
ALTER TABLE EventosFIAD
DROP COLUMN FechaEvento, HoraFin, TipoEvento, DiaInicio, DiaFin;
GO

PRINT 'Estructura de EventosFIAD actualizada exitosamente';
GO
