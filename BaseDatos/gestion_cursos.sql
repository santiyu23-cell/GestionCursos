-- BASE DE DATOS: gestion_cursos
-- Sistema de Gestión de Cursos - ASP.NET Core MVC + MySQL

CREATE DATABASE IF NOT EXISTS gestion_cursos
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_general_ci;

USE gestion_cursos;

CREATE TABLE IF NOT EXISTS cursos (
    curso_id INT NOT NULL AUTO_INCREMENT,
    nombre VARCHAR(100) NOT NULL,
    descripcion TEXT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE NOT NULL,
    PRIMARY KEY (curso_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE IF NOT EXISTS estudiantes (
    estudiante_id INT NOT NULL AUTO_INCREMENT,
    nombre VARCHAR(80) NOT NULL,
    apellido VARCHAR(80) NOT NULL,
    email VARCHAR(120) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    PRIMARY KEY (estudiante_id),
    UNIQUE KEY uq_estudiantes_email (email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE IF NOT EXISTS inscripciones (
    inscripcion_id INT NOT NULL AUTO_INCREMENT,
    curso_id INT NOT NULL,
    estudiante_id INT NOT NULL,
    fecha_inscripcion DATETIME DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (inscripcion_id),
    UNIQUE KEY uq_estudiante_curso (curso_id, estudiante_id),
    KEY idx_inscripciones_estudiante (estudiante_id),
    CONSTRAINT fk_inscripciones_curso
        FOREIGN KEY (curso_id) REFERENCES cursos (curso_id)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT fk_inscripciones_estudiante
        FOREIGN KEY (estudiante_id) REFERENCES estudiantes (estudiante_id)
        ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

