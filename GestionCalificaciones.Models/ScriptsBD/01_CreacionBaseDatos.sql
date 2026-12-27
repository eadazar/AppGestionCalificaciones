/* 
   Script para la creación de la base de datos GestionCalificaciones.
*/

IF DB_ID('GestionCalificaciones') IS NULL
BEGIN
    CREATE DATABASE GestionCalificaciones;
    PRINT 'Base de datos GestionCalificaciones creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La base de datos GestionCalificaciones ya existe.';
END
GO

USE GestionCalificaciones;
GO
