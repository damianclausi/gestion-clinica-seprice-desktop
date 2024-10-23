-- Creación de la base de datos
DROP DATABASE IF EXISTS COMD_E2_sistema_consultorios;
CREATE DATABASE IF NOT EXISTS COMD_E2_sistema_consultorios;
USE COMD_E2_sistema_consultorios;


-- Creación de la tabla roles
CREATE TABLE roles (
  RolUsu INT,
  NomRol VARCHAR(30),
  PRIMARY KEY (RolUsu)
);

-- Creación de la tabla usuario

CREATE TABLE usuario (
  CodUsu INT AUTO_INCREMENT,
  NombreUsu VARCHAR(20),
  PassUsu VARCHAR(15),
  RolUsu INT,
  Activo BOOLEAN DEFAULT TRUE,
  PRIMARY KEY (CodUsu),
  FOREIGN KEY (RolUsu) REFERENCES roles (RolUsu)
);


-- Creación de la tabla pacientes
CREATE TABLE pacientes (
  idPaciente INT AUTO_INCREMENT PRIMARY KEY,
  nombre VARCHAR(50) NOT NULL,
  apellido VARCHAR(50) NOT NULL,
  documentoIdentidad VARCHAR(20) NOT NULL UNIQUE,
  email VARCHAR(100) NOT NULL,
  obraSocial VARCHAR(100)
);

-- Creación de la tabla historias_clinicas
CREATE TABLE historias_clinicas (
  idHistoriaClinica INT AUTO_INCREMENT PRIMARY KEY,
  notas TEXT,
  idPaciente INT NOT NULL,
  FOREIGN KEY (idPaciente) REFERENCES pacientes(idPaciente)
);

-- Creación de la tabla especialidades
CREATE TABLE especialidades (
  idEspecialidad INT AUTO_INCREMENT PRIMARY KEY,
  nombre VARCHAR(100) NOT NULL,
  duracionPorDefecto INT NOT NULL
);

-- Creación de la tabla profesionales_medicos
CREATE TABLE profesionales_medicos (
  idProfesionalMedico INT AUTO_INCREMENT PRIMARY KEY,
  nombre VARCHAR(50) NOT NULL,
  apellido VARCHAR(50) NOT NULL,
  matricula VARCHAR(20) NOT NULL UNIQUE,
  tarifaPorConsulta DECIMAL(10, 2) NOT NULL,
  idEspecialidad INT NOT NULL,
  FOREIGN KEY (idEspecialidad) REFERENCES especialidades(idEspecialidad)
);

-- Creación de la tabla agendas
CREATE TABLE agendas (
  idAgenda INT AUTO_INCREMENT PRIMARY KEY,
  fecha DATE NOT NULL,
  sobreturnosPermitidos BOOLEAN NOT NULL,
  idProfesionalMedico INT NOT NULL,
  FOREIGN KEY (idProfesionalMedico) REFERENCES profesionales_medicos(idProfesionalMedico)
);

-- Creación de la tabla franjas_horarias
CREATE TABLE franjas_horarias (
  idFranjaHoraria INT AUTO_INCREMENT PRIMARY KEY,
  horaInicio TIME NOT NULL,
  horaFin TIME NOT NULL,
  estaReservado BOOLEAN NOT NULL,
  idAgenda INT NOT NULL,
  FOREIGN KEY (idAgenda) REFERENCES agendas(idAgenda)
);

-- Creación de la tabla turnos
CREATE TABLE turnos (
  idTurno INT AUTO_INCREMENT PRIMARY KEY,
  fecha DATE NOT NULL,
  hora TIME NOT NULL,
  estado VARCHAR(50) NOT NULL,
  metodoReserva VARCHAR(50) NOT NULL,
  modalidadPago VARCHAR(50) NOT NULL,
  horaAcreditacion DATETIME NOT NULL,
  tiempoEspera INT NOT NULL,
  horaAtencion DATETIME NOT NULL,
  idPaciente INT NOT NULL,
  idProfesionalMedico INT NOT NULL,
  idFranjaHoraria INT NOT NULL,
  FOREIGN KEY (idPaciente) REFERENCES pacientes(idPaciente),
  FOREIGN KEY (idProfesionalMedico) REFERENCES profesionales_medicos(idProfesionalMedico),
  FOREIGN KEY (idFranjaHoraria) REFERENCES franjas_horarias(idFranjaHoraria)
);

-- Creación de la tabla pagos
CREATE TABLE pagos (
  idPago INT AUTO_INCREMENT PRIMARY KEY,
  monto DECIMAL(10, 2) NOT NULL,
  fecha DATE NOT NULL,
  metodo VARCHAR(50) NOT NULL,
  estado VARCHAR(50) NOT NULL,
  tipoPago VARCHAR(50) NOT NULL,
  idPaciente INT NOT NULL,
  idTurno INT NOT NULL,
  FOREIGN KEY (idPaciente) REFERENCES pacientes(idPaciente),
  FOREIGN KEY (idTurno) REFERENCES turnos(idTurno)
);

-- Creación de la tabla liquidaciones
CREATE TABLE liquidaciones (
  idLiquidacion INT AUTO_INCREMENT PRIMARY KEY,
  fechaInicio DATE NOT NULL,
  fechaFin DATE NOT NULL,
  montoTotal DECIMAL(10, 2) NOT NULL,
  numeroPacientes INT NOT NULL,
  detalles TEXT,
  idProfesionalMedico INT NOT NULL,
  FOREIGN KEY (idProfesionalMedico) REFERENCES profesionales_medicos(idProfesionalMedico)
);

-- Inserción de datos en la tabla pacientes
INSERT INTO pacientes (nombre, apellido, documentoIdentidad, email, obraSocial) VALUES
('Juan', 'Pérez', '12345678', 'juan.perez@example.com', 'OSDE'),
('María', 'García', '23456789', 'maria.garcia@example.com', 'Swiss Medical'),
('Pedro', 'López', '34567890', 'pedro.lopez@example.com', 'Galeno'),
('Ana', 'Martínez', '45678901', 'ana.martinez@example.com', NULL),
('Carlos', 'González', '56789012', 'carlos.gonzalez@example.com', 'Medicus'),
('Laura', 'Rodríguez', '67890123', 'laura.rodriguez@example.com', 'OSDE'),
('Luis', 'Fernández', '78901234', 'luis.fernandez@example.com', 'Swiss Medical'),
('Sofía', 'Sánchez', '89012345', 'sofia.sanchez@example.com', 'Galeno'),
('Diego', 'Ramírez', '90123456', 'diego.ramirez@example.com', 'Medicus'),
('Lucía', 'Torres', '01234567', 'lucia.torres@example.com', NULL);

-- Inserción de datos en la tabla historias_clinicas
INSERT INTO historias_clinicas (notas, idPaciente) VALUES
('Paciente masculino de 35 años, antecedentes de ansiedad moderada. Se inició tratamiento cognitivo-conductual el 10/09/2023. Buena adherencia al tratamiento.', 1),
('Paciente femenina de 28 años, sin antecedentes clínicos relevantes. Consulta por dolor lumbar debido a mala postura en el trabajo. Se recomienda fisioterapia y ejercicios de fortalecimiento.', 2),
('Paciente masculino de 50 años con hipertensión arterial controlada. Presenta molestias en el pecho durante el ejercicio. Se realizan estudios cardíacos y se ajusta medicación.', 3),
('Paciente femenina de 4 años, acude a control pediátrico. Desarrollo psicomotor acorde a la edad. Vacunación al día.', 4),
('Paciente masculino de 45 años con dermatitis atópica crónica. Se prescribe tratamiento tópico y se recomienda evitar alérgenos conocidos.', 5),
('Paciente femenina de 30 años, sufre esguince de tobillo grado II practicando deporte. Se indica reposo, fisioterapia y uso de vendaje compresivo.', 6),
('Paciente masculino de 40 años, antecedentes de depresión leve. Se retoma terapia psicológica y se evalúa respuesta al tratamiento.', 7),
('Paciente femenina de 25 años con contracturas musculares en la espalda. Se prescribe fisioterapia y técnicas de relajación muscular.', 8),
('Paciente masculino de 38 años, consulta por dolores abdominales recurrentes. Se realizan estudios gastroenterológicos y se diagnostica gastritis. Se prescribe dieta y medicación correspondiente.', 9),
('Paciente femenina de 60 años con migrañas frecuentes. Se inician estudios neurológicos y se prescribe medicación para el manejo del dolor.', 10);

-- Inserción de datos en la tabla especialidades
INSERT INTO especialidades (nombre, duracionPorDefecto) VALUES
('Salud Mental', 30),
('Fisio-Kinesiología', 25),
('Cardiología', 15),
('Pediatría', 15),
('Dermatología', 15),
('Traumatología', 15),
('Ginecología', 15),
('Neurología', 15),
('Odontología', 15),
('Oftalmología', 15);

-- Inserción de datos en la tabla profesionales_medicos
INSERT INTO profesionales_medicos (nombre, apellido, matricula, tarifaPorConsulta, idEspecialidad) VALUES
('Miguel', 'Suárez', 'MAT1234', 1500.00, 1),  -- Salud Mental
('Elena', 'Ramos', 'MAT2345', 1200.00, 2),    -- Fisio-Kinesiología
('Javier', 'Luna', 'MAT3456', 1000.00, 3),    -- Cardiología
('Alicia', 'Méndez', 'MAT4567', 1000.00, 4),  -- Pediatría
('Roberto', 'Díaz', 'MAT5678', 1000.00, 5),   -- Dermatología
('Isabel', 'Herrera', 'MAT6789', 1000.00, 6), -- Traumatología
('Carlos', 'Ponce', 'MAT7890', 1500.00, 1),   -- Salud Mental
('Laura', 'Castro', 'MAT8901', 1200.00, 2),   -- Fisio-Kinesiología
('Antonio', 'Soto', 'MAT9012', 1000.00, 7),   -- Ginecología
('Marta', 'Vega', 'MAT0123', 1000.00, 8);     -- Neurología

-- Inserción de datos en la tabla agendas
INSERT INTO agendas (fecha, sobreturnosPermitidos, idProfesionalMedico) VALUES
('2023-10-10', TRUE, 1),
('2023-10-11', TRUE, 2),
('2023-10-12', TRUE, 3),
('2023-10-13', TRUE, 4),
('2023-10-14', TRUE, 5),
('2023-10-15', TRUE, 6),
('2023-10-16', TRUE, 7),
('2023-10-17', TRUE, 8),
('2023-10-18', TRUE, 9),
('2023-10-19', TRUE, 10);

-- Inserción de datos en la tabla franjas_horarias
INSERT INTO franjas_horarias (horaInicio, horaFin, estaReservado, idAgenda) VALUES
('09:00:00', '09:30:00', TRUE, 1),  -- Salud Mental
('09:00:00', '09:25:00', TRUE, 2),  -- Fisio-Kinesiología
('09:00:00', '09:15:00', TRUE, 3),  -- Cardiología
('09:15:00', '09:30:00', TRUE, 4),  -- Pediatría
('09:30:00', '09:45:00', TRUE, 5),  -- Dermatología
('09:45:00', '10:00:00', TRUE, 6),  -- Traumatología
('10:00:00', '10:30:00', TRUE, 7),  -- Salud Mental
('10:00:00', '10:25:00', TRUE, 8),  -- Fisio-Kinesiología
('10:15:00', '10:30:00', TRUE, 9),  -- Ginecología
('10:30:00', '10:45:00', TRUE, 10); -- Neurología

-- Inserción de datos en la tabla turnos
INSERT INTO turnos (fecha, hora, estado, metodoReserva, modalidadPago, horaAcreditacion, tiempoEspera, horaAtencion, idPaciente, idProfesionalMedico, idFranjaHoraria) VALUES
('2023-10-10', '09:00:00', 'Programado', 'Personal', 'Obra Social', '2023-10-10 08:50:00', 10, '2023-10-10 09:00:00', 1, 1, 1),
('2023-10-11', '09:00:00', 'Programado', 'Telefónico', 'Particular', '2023-10-11 08:55:00', 5, '2023-10-11 09:00:00', 2, 2, 2),
('2023-10-12', '09:00:00', 'Programado', 'Personal', 'Obra Social', '2023-10-12 08:45:00', 15, '2023-10-12 09:00:00', 3, 3, 3),
('2023-10-13', '09:15:00', 'Programado', 'Telefónico', 'Particular', '2023-10-13 09:05:00', 10, '2023-10-13 09:15:00', 4, 4, 4),
('2023-10-14', '09:30:00', 'Programado', 'Personal', 'Obra Social', '2023-10-14 09:20:00', 10, '2023-10-14 09:30:00', 5, 5, 5),
('2023-10-15', '09:45:00', 'Programado', 'Telefónico', 'Particular', '2023-10-15 09:35:00', 10, '2023-10-15 09:45:00', 6, 6, 6),
('2023-10-16', '10:00:00', 'Programado', 'Personal', 'Obra Social', '2023-10-16 09:50:00', 10, '2023-10-16 10:00:00', 7, 7, 7),
('2023-10-17', '10:00:00', 'Programado', 'Telefónico', 'Particular', '2023-10-17 09:55:00', 5, '2023-10-17 10:00:00', 8, 8, 8),
('2023-10-18', '10:15:00', 'Programado', 'Personal', 'Obra Social', '2023-10-18 10:05:00', 10, '2023-10-18 10:15:00', 9, 9, 9),
('2023-10-19', '10:30:00', 'Programado', 'Telefónico', 'Particular', '2023-10-19 10:20:00', 10, '2023-10-19 10:30:00', 10, 10, 10);

-- Inserción de datos en la tabla pagos
INSERT INTO pagos (monto, fecha, metodo, estado, tipoPago, idPaciente, idTurno) VALUES
(1500.00, '2023-10-10', 'Efectivo', 'Pagado', 'Consulta', 1, 1),
(1200.00, '2023-10-11', 'Tarjeta', 'Pagado', 'Consulta', 2, 2),
(1000.00, '2023-10-12', 'Efectivo', 'Pagado', 'Consulta', 3, 3),
(1000.00, '2023-10-13', 'Tarjeta', 'Pagado', 'Consulta', 4, 4),
(1000.00, '2023-10-14', 'Efectivo', 'Pagado', 'Consulta', 5, 5),
(1000.00, '2023-10-15', 'Tarjeta', 'Pagado', 'Consulta', 6, 6),
(1500.00, '2023-10-16', 'Efectivo', 'Pagado', 'Consulta', 7, 7),
(1200.00, '2023-10-17', 'Transferencia', 'Pagado', 'Consulta', 8, 8),
(1000.00, '2023-10-18', 'Efectivo', 'Pagado', 'Consulta', 9, 9),
(1000.00, '2023-10-19', 'Tarjeta', 'Pagado', 'Consulta', 10, 10);

-- Inserción de datos en la tabla liquidaciones
INSERT INTO liquidaciones (fechaInicio, fechaFin, montoTotal, numeroPacientes, detalles, idProfesionalMedico) VALUES
('2023-10-01', '2023-10-31', 1500.00, 1, 'Liquidación de octubre para Miguel Suárez', 1),
('2023-10-01', '2023-10-31', 1200.00, 1, 'Liquidación de octubre para Elena Ramos', 2),
('2023-10-01', '2023-10-31', 1000.00, 1, 'Liquidación de octubre para Javier Luna', 3),
('2023-10-01', '2023-10-31', 1000.00, 1, 'Liquidación de octubre para Alicia Méndez', 4),
('2023-10-01', '2023-10-31', 1000.00, 1, 'Liquidación de octubre para Roberto Díaz', 5),
('2023-10-01', '2023-10-31', 1000.00, 1, 'Liquidación de octubre para Isabel Herrera', 6),
('2023-10-01', '2023-10-31', 1500.00, 1, 'Liquidación de octubre para Carlos Ponce', 7),
('2023-10-01', '2023-10-31', 1200.00, 1, 'Liquidación de octubre para Laura Castro', 8),
('2023-10-01', '2023-10-31', 1000.00, 1, 'Liquidación de octubre para Antonio Soto', 9),
('2023-10-01', '2023-10-31', 1000.00, 1, 'Liquidación de octubre para Marta Vega', 10);

-- -------------------------------------------------------------------------------------
-- INGRESO DE USUARIOS------------------------------------------------------------------
-- -------------------------------------------------------------------------------------
INSERT INTO roles VALUES
(120,'Administrador'),
(121,'Medico');

INSERT INTO usuario (CodUsu,NombreUsu,PassUsu,RolUsu) VALUES
(29,'prueba','123456',121),
(30,'cristian1','123456',121),
(31,'cristian2','123456',121),
(32,'antonio','123456',121),
(33,'daniel','123456',121),
(34,'damian','123456',121),
(26,'admin','admin',120);

-- -------------------------------------------------------------------------------------
-- FIN DE USUARIOS----------------------------------------------------------------------
-- -------------------------------------------------------------------------------------

-- -------------------------------------------------------------------------------------
-- INICIO PROCEDURE IngresoLogin---------------------------------------------------------
-- -------------------------------------------------------------------------------------

DELIMITER //
CREATE PROCEDURE IngresoLogin(IN Usu VARCHAR(20), IN Pass VARCHAR(15))
BEGIN
  /* proyecto en la consulta el rol que tiene el usuario que ingresa */
  SELECT NomRol
  FROM usuario u 
  INNER JOIN roles r ON u.RolUsu = r.RolUsu
  WHERE NombreUsu = Usu AND PassUsu = Pass /* se compara con los parametros */
    AND Activo = 1; /* el usuario debe estar activo */
END //
DELIMITER ;

-- -------------------------------------------------------------------------------------
-- FIN PROCEDURE IngresoLogin-----------------------------------------------------------
-- -------------------------------------------------------------------------------------

-- -------------------------------------------------------------------------------------
-- INICIO PROCEDURE GenerarTurnosDisponibles---------------------------------------------------------
-- -------------------------------------------------------------------------------------

DELIMITER //

CREATE PROCEDURE GenerarTurnosDisponibles()
BEGIN
  DECLARE done_professionals INT DEFAULT FALSE;
  DECLARE p_idProfesionalMedico INT;
  DECLARE p_idEspecialidad INT;
  DECLARE p_duracionPorDefecto INT;

  DECLARE currentDate DATE;
  DECLARE date_counter INT DEFAULT 0;

  DECLARE idAgenda INT;
  DECLARE start_time TIME;
  DECLARE end_time TIME;
  DECLARE total_minutes INT;
  DECLARE num_slots INT;
  DECLARE slot_counter INT;
  DECLARE slot_start_time TIME;
  DECLARE slot_end_time TIME;

  DECLARE professional_cursor CURSOR FOR
    SELECT idProfesionalMedico, idEspecialidad FROM profesionales_medicos;
  DECLARE CONTINUE HANDLER FOR NOT FOUND SET done_professionals = TRUE;

  OPEN professional_cursor;
  read_professionals_loop: LOOP
    FETCH professional_cursor INTO p_idProfesionalMedico, p_idEspecialidad;
    IF done_professionals THEN
      LEAVE read_professionals_loop;
    END IF;

    -- Obtener la duración por defecto de la especialidad del profesional
    SELECT duracionPorDefecto INTO p_duracionPorDefecto
    FROM especialidades
    WHERE idEspecialidad = p_idEspecialidad;

    -- Bucle sobre los próximos 30 días
    SET date_counter = 0;
    date_loop: WHILE date_counter < 30 DO
      SET currentDate = CURDATE() + INTERVAL date_counter DAY;

      -- Insertar en agendas
      INSERT INTO agendas (fecha, sobreturnosPermitidos, idProfesionalMedico)
      VALUES (currentDate, TRUE, p_idProfesionalMedico);

      SET idAgenda = LAST_INSERT_ID();

      -- Generar franjas horarias para esta agenda
      SET start_time = '09:00:00';
      SET end_time = '17:00:00';

      -- Calcular el número de franjas horarias
      SET total_minutes = TIME_TO_SEC(TIMEDIFF(end_time, start_time)) / 60;
      SET num_slots = FLOOR(total_minutes / p_duracionPorDefecto);
      SET slot_counter = 0;

      time_slot_loop: WHILE slot_counter < num_slots DO
        SET slot_start_time = ADDTIME(start_time, SEC_TO_TIME(slot_counter * p_duracionPorDefecto * 60));
        SET slot_end_time = ADDTIME(slot_start_time, SEC_TO_TIME(p_duracionPorDefecto * 60));

        INSERT INTO franjas_horarias (horaInicio, horaFin, estaReservado, idAgenda)
        VALUES (slot_start_time, slot_end_time, FALSE, idAgenda);

        SET slot_counter = slot_counter + 1;
      END WHILE time_slot_loop;

      SET date_counter = date_counter + 1;
    END WHILE date_loop;
  END LOOP read_professionals_loop;

  CLOSE professional_cursor;
END //

DELIMITER ;

call  GenerarTurnosDisponibles();