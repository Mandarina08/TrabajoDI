-- 1. Pilotos
INSERT INTO karts.pilotos (nombre, apellidos, apodo, telefono, fecha_nacimiento, nivel, activo)
VALUES ('Carlos', 'Sainz', 'Smooth Operator', '600111222', '1994-09-01', 'Pro', TRUE);

INSERT INTO karts.pilotos (nombre, apellidos, apodo, telefono, fecha_nacimiento, nivel, activo)
VALUES ('Laura', 'Gómez', 'Rayo', '600222333', '1999-05-14', 'Amateur', TRUE);

INSERT INTO karts.pilotos (nombre, apellidos, apodo, telefono, fecha_nacimiento, nivel, activo)
VALUES ('Mateo', 'Ruiz', NULL, '600333444', '2014-11-20', 'Junior', TRUE);

INSERT INTO karts.pilotos (nombre, apellidos, apodo, telefono, fecha_nacimiento, nivel, activo)
VALUES ('Sofía', 'Martín', 'TurboSofi', '600444555', '2001-03-08', 'Amateur', TRUE);

INSERT INTO karts.pilotos (nombre, apellidos, apodo, telefono, fecha_nacimiento, nivel, activo)
VALUES ('Diego', 'Navarro', 'El Bala', '600555666', '1996-07-30', 'Pro', TRUE);

-- 2. Karts
INSERT INTO karts.karts (numero_dorsal, modelo, categoria, horas_uso, estado)
VALUES (1, 'Sodi RT8', 'Adulto', 18.50, 'Disponible');

INSERT INTO karts.karts (numero_dorsal, modelo, categoria, horas_uso, estado)
VALUES (4, 'Sodi RT8', 'Adulto', 45.50, 'En Taller');

INSERT INTO karts.karts (numero_dorsal, modelo, categoria, horas_uso, estado)
VALUES (7, 'CRG Centuri', 'Adulto', 21.00, 'Disponible');

INSERT INTO karts.karts (numero_dorsal, modelo, categoria, horas_uso, estado)
VALUES (11, 'Sodi LR5', 'Junior', 32.00, 'En Taller');

INSERT INTO karts.karts (numero_dorsal, modelo, categoria, horas_uso, estado)
VALUES (15, 'Sodi 2Drive', 'Biplaza', 52.25, 'Disponible');

INSERT INTO karts.karts (numero_dorsal, modelo, categoria, horas_uso, estado)
VALUES (22, 'CRG Centuri', 'Adulto', 10.00, 'En Pista');

-- 3. Sesiones
INSERT INTO karts.sesiones (fecha_hora, circuito, duracion_minutos, precio_por_piloto, estado)
VALUES ('2026-12-03 16:00:00', 'Outdoor', 10, 18.00, 'Finalizada');

INSERT INTO karts.sesiones (fecha_hora, circuito, duracion_minutos, precio_por_piloto, estado)
VALUES ('2026-12-03 17:30:00', 'Indoor', 10, 15.00, 'En Curso');

INSERT INTO karts.sesiones (fecha_hora, circuito, duracion_minutos, precio_por_piloto, estado)
VALUES ('2026-12-03 19:00:00', 'Largo', 15, 24.00, 'Programada');

INSERT INTO karts.sesiones (fecha_hora, circuito, duracion_minutos, precio_por_piloto, estado)
VALUES ('2026-12-01 18:00:00', 'Outdoor', 10, 18.00, 'Finalizada');

-- 4. Participaciones (asumiendo ids 1..5 en pilotos, 1..6 en karts y 1..4 en sesiones)
INSERT INTO karts.participaciones (sesion_id, piloto_id, kart_id, mejor_vuelta_ms, vueltas_completadas, posicion_final, pagado)
VALUES (1, 1, 3, 48312, 12, 1, TRUE);

INSERT INTO karts.participaciones (sesion_id, piloto_id, kart_id, mejor_vuelta_ms, vueltas_completadas, posicion_final, pagado)
VALUES (1, 2, 1, 50145, 12, 2, TRUE);

INSERT INTO karts.participaciones (sesion_id, piloto_id, kart_id, mejor_vuelta_ms, vueltas_completadas, posicion_final, pagado)
VALUES (1, 4, 6, 51290, 11, 3, FALSE);

INSERT INTO karts.participaciones (sesion_id, piloto_id, kart_id, mejor_vuelta_ms, vueltas_completadas, posicion_final, pagado)
VALUES (2, 2, 1, 34890, 8, NULL, TRUE);

INSERT INTO karts.participaciones (sesion_id, piloto_id, kart_id, mejor_vuelta_ms, vueltas_completadas, posicion_final, pagado)
VALUES (2, 5, 6, 34510, 8, NULL, TRUE);

INSERT INTO karts.participaciones (sesion_id, piloto_id, kart_id, mejor_vuelta_ms, vueltas_completadas, posicion_final, pagado)
VALUES (3, 1, 3, NULL, 0, NULL, TRUE);

INSERT INTO karts.participaciones (sesion_id, piloto_id, kart_id, mejor_vuelta_ms, vueltas_completadas, posicion_final, pagado)
VALUES (3, 3, 4, NULL, 0, NULL, FALSE);

INSERT INTO karts.participaciones (sesion_id, piloto_id, kart_id, mejor_vuelta_ms, vueltas_completadas, posicion_final, pagado)
VALUES (3, 4, 5, NULL, 0, NULL, FALSE);

INSERT INTO karts.participaciones (sesion_id, piloto_id, kart_id, mejor_vuelta_ms, vueltas_completadas, posicion_final, pagado)
VALUES (4, 5, 3, 48690, 12, 1, TRUE);

INSERT INTO karts.participaciones (sesion_id, piloto_id, kart_id, mejor_vuelta_ms, vueltas_completadas, posicion_final, pagado)
VALUES (4, 1, 6, 48805, 12, 2, TRUE);

INSERT INTO karts.participaciones (sesion_id, piloto_id, kart_id, mejor_vuelta_ms, vueltas_completadas, posicion_final, pagado)
VALUES (4, 2, 1, 50400, 11, 3, TRUE);

-- 5. Mantenimientos
INSERT INTO karts.mantenimientos (kart_id, fecha, tipo, descripcion, coste, resuelto)
VALUES (2, '2026-12-03', 'Frenos', 'Pastillas traseras desgastadas tras 45.5h de uso.', 65.00, FALSE);

INSERT INTO karts.mantenimientos (kart_id, fecha, tipo, descripcion, coste, resuelto)
VALUES (4, '2026-12-03', 'Cambio neumaticos', 'Sustitución de juego de neumáticos delanteros por desgaste.', 140.00, FALSE);

INSERT INTO karts.mantenimientos (kart_id, fecha, tipo, descripcion, coste, resuelto)
VALUES (5, '2026-11-30', 'Revision general', 'Revisión de 50 horas: tensado de cadena y niveles.', 85.50, TRUE);

INSERT INTO karts.mantenimientos (kart_id, fecha, tipo, descripcion, coste, resuelto)
VALUES (1, '2026-11-23', 'Motor', 'Limpieza de carburador y cambio de bujía.', 45.00, TRUE);