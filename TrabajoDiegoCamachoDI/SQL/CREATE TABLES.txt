-- Opcional: crear base de datos (ejecutar conectado a 'postgres' si aún no existe)
-- CREATE DATABASE karting_db;
-- \c karting_db

-- 1. Crear el esquema 'karts'
CREATE SCHEMA IF NOT EXISTS karts;

-- Opcional: fijar 'karts' como esquema por defecto en la sesión o en la BD/usuario
-- ALTER DATABASE karting_db SET search_path TO karts, public;
SET search_path TO karts, public;

-- 2. Tabla de Pilotos
CREATE TABLE IF NOT EXISTS karts.pilotos (
    id SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    apellidos VARCHAR(150) NOT NULL,
    apodo VARCHAR(60),
    telefono VARCHAR(25) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    nivel VARCHAR(20) NOT NULL DEFAULT 'Amateur'
        CONSTRAINT chk_pilotos_nivel CHECK (nivel IN ('Junior', 'Amateur', 'Pro')),
    activo BOOLEAN NOT NULL DEFAULT TRUE
);

-- 3. Tabla de Karts
CREATE TABLE IF NOT EXISTS karts.karts (
    id SERIAL PRIMARY KEY,
    numero_dorsal INTEGER NOT NULL
        CONSTRAINT uq_karts_dorsal UNIQUE,
    modelo VARCHAR(100) NOT NULL,
    categoria VARCHAR(20) NOT NULL
        CONSTRAINT chk_karts_categoria CHECK (categoria IN ('Junior', 'Adulto', 'Biplaza')),
    horas_uso NUMERIC(8, 2) NOT NULL DEFAULT 0.00
        CONSTRAINT chk_karts_horas CHECK (horas_uso >= 0),
    estado VARCHAR(20) NOT NULL DEFAULT 'Disponible'
        CONSTRAINT chk_karts_estado CHECK (estado IN ('Disponible', 'En Pista', 'En Taller', 'Baja'))
);

-- 4. Tabla de Sesiones (Tandas en pista)
CREATE TABLE IF NOT EXISTS karts.sesiones (
    id SERIAL PRIMARY KEY,
    fecha_hora TIMESTAMP NOT NULL,
    circuito VARCHAR(20) NOT NULL
        CONSTRAINT chk_sesiones_circuito CHECK (circuito IN ('Indoor', 'Outdoor', 'Largo')),
    duracion_minutos INTEGER NOT NULL DEFAULT 10
        CONSTRAINT chk_sesiones_duracion CHECK (duracion_minutos > 0),
    precio_por_piloto NUMERIC(8, 2) NOT NULL DEFAULT 15.00
        CONSTRAINT chk_sesiones_precio CHECK (precio_por_piloto >= 0),
    estado VARCHAR(20) NOT NULL DEFAULT 'Programada'
        CONSTRAINT chk_sesiones_estado CHECK (estado IN ('Programada', 'En Curso', 'Finalizada', 'Cancelada'))
);

-- 5. Tabla de Participaciones (Relación N:M entre Sesiones, Pilotos y Karts)
CREATE TABLE IF NOT EXISTS karts.participaciones (
    id SERIAL PRIMARY KEY,
    sesion_id INTEGER NOT NULL,
    piloto_id INTEGER NOT NULL,
    kart_id INTEGER NOT NULL,
    mejor_vuelta_ms INTEGER
        CONSTRAINT chk_participaciones_vuelta CHECK (mejor_vuelta_ms IS NULL OR mejor_vuelta_ms > 0),
    vueltas_completadas INTEGER NOT NULL DEFAULT 0
        CONSTRAINT chk_participaciones_vueltas CHECK (vueltas_completadas >= 0),
    posicion_final INTEGER
        CONSTRAINT chk_participaciones_posicion CHECK (posicion_final IS NULL OR posicion_final > 0),
    pagado BOOLEAN NOT NULL DEFAULT FALSE,

    CONSTRAINT fk_participaciones_sesiones FOREIGN KEY (sesion_id)
        REFERENCES karts.sesiones(id) ON DELETE CASCADE,
    CONSTRAINT fk_participaciones_pilotos FOREIGN KEY (piloto_id)
        REFERENCES karts.pilotos(id) ON DELETE RESTRICT,
    CONSTRAINT fk_participaciones_karts FOREIGN KEY (kart_id)
        REFERENCES karts.karts(id) ON DELETE RESTRICT,

    CONSTRAINT uq_sesion_piloto UNIQUE (sesion_id, piloto_id),
    CONSTRAINT uq_sesion_kart UNIQUE (sesion_id, kart_id)
);

-- 6. Tabla de Mantenimientos (Relación 1:N con Karts)
CREATE TABLE IF NOT EXISTS karts.mantenimientos (
    id SERIAL PRIMARY KEY,
    kart_id INTEGER NOT NULL,
    fecha DATE NOT NULL DEFAULT CURRENT_DATE,
    tipo VARCHAR(30) NOT NULL
        CONSTRAINT chk_mantenimientos_tipo CHECK (
            tipo IN ('Cambio neumaticos', 'Frenos', 'Motor', 'Revision general', 'Chasis')
        ),
    descripcion TEXT NOT NULL,
    coste NUMERIC(8, 2) NOT NULL DEFAULT 0.00
        CONSTRAINT chk_mantenimientos_coste CHECK (coste >= 0),
    resuelto BOOLEAN NOT NULL DEFAULT FALSE,

    CONSTRAINT fk_mantenimientos_karts FOREIGN KEY (kart_id)
        REFERENCES karts.karts(id) ON DELETE CASCADE
);

-- Índices dentro del esquema karts
CREATE INDEX IF NOT EXISTS idx_participaciones_sesion ON karts.participaciones(sesion_id);
CREATE INDEX IF NOT EXISTS idx_participaciones_piloto ON karts.participaciones(piloto_id);
CREATE INDEX IF NOT EXISTS idx_participaciones_tiempo ON karts.participaciones(mejor_vuelta_ms);
CREATE INDEX IF NOT EXISTS idx_mantenimientos_kart ON karts.mantenimientos(kart_id);
CREATE INDEX IF NOT EXISTS idx_sesiones_fecha ON karts.sesiones(fecha_hora);