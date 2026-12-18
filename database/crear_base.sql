-- Base independiente: no modifica la base del Hito 2.
CREATE DATABASE IF NOT EXISTS mesa_ayuda_final CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE mesa_ayuda_final;
CREATE TABLE IF NOT EXISTS categorias (
 id INT AUTO_INCREMENT PRIMARY KEY, nombre VARCHAR(100) NOT NULL UNIQUE,
 CHECK (CHAR_LENGTH(TRIM(nombre)) > 0)
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS tecnicos (
 id INT AUTO_INCREMENT PRIMARY KEY, nombre VARCHAR(100) NOT NULL,
 especialidad VARCHAR(100) NOT NULL, activo BOOLEAN NOT NULL DEFAULT TRUE,
 CHECK (CHAR_LENGTH(TRIM(nombre)) > 0), CHECK (CHAR_LENGTH(TRIM(especialidad)) > 0), CHECK (activo IN (0,1))
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS tickets (
 id INT AUTO_INCREMENT PRIMARY KEY, titulo VARCHAR(150) NOT NULL, descripcion TEXT NOT NULL,
 categoria_id INT NOT NULL, prioridad ENUM('Baja','Media','Alta') NOT NULL,
 estado ENUM('Abierto','En atención','Cerrado') NOT NULL DEFAULT 'Abierto',
 tecnico_id INT NULL, fecha_creacion DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6), fecha_cierre DATETIME(6) NULL,
 FOREIGN KEY (categoria_id) REFERENCES categorias(id), FOREIGN KEY (tecnico_id) REFERENCES tecnicos(id),
 CHECK (CHAR_LENGTH(TRIM(titulo)) > 0), CHECK (CHAR_LENGTH(TRIM(descripcion)) > 0),
 CHECK ((estado='Cerrado' AND fecha_cierre IS NOT NULL AND fecha_cierre>=fecha_creacion AND tecnico_id IS NOT NULL) OR (estado<>'Cerrado' AND fecha_cierre IS NULL)),
 INDEX (estado), INDEX (prioridad)
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS cambios_estado (
 id INT AUTO_INCREMENT PRIMARY KEY, ticket_id INT NOT NULL,
 estado_anterior ENUM('Abierto','En atención','Cerrado') NOT NULL,
 estado_nuevo ENUM('Abierto','En atención','Cerrado') NOT NULL,
 motivo TEXT NOT NULL, fecha DATETIME(6) NOT NULL,
 FOREIGN KEY (ticket_id) REFERENCES tickets(id),
 CHECK (estado_anterior<>estado_nuevo), CHECK (CHAR_LENGTH(TRIM(motivo))>0), INDEX (ticket_id, fecha, id)
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS comentarios (
 id INT AUTO_INCREMENT PRIMARY KEY, ticket_id INT NOT NULL, texto TEXT NOT NULL,
 fecha DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
 FOREIGN KEY (ticket_id) REFERENCES tickets(id), CHECK (CHAR_LENGTH(TRIM(texto))>0), INDEX (ticket_id, fecha, id)
) ENGINE=InnoDB;
INSERT IGNORE INTO categorias(nombre) VALUES ('Hardware'),('Software'),('Redes'),('Otros');
