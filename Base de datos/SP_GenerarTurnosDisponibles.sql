DELIMITER //

CREATE PROCEDURE GenerateAvailableAppointments()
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
