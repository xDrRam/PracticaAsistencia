CREATE TABLE IF NOT EXISTS Alumno (
    idAlumno  INT AUTO_INCREMENT PRIMARY KEY,
    matricula VARCHAR(20)  NOT NULL UNIQUE,
    nombre    VARCHAR(80)  NOT NULL,
    apellidos VARCHAR(120) NOT NULL
);

CREATE TABLE IF NOT EXISTS Materia (
    idMateria INT AUTO_INCREMENT PRIMARY KEY,
    nombre    VARCHAR(80) NOT NULL,
    cve       VARCHAR(20) NOT NULL
);

CREATE TABLE IF NOT EXISTS Asistencia (
    idAsistencia INT AUTO_INCREMENT PRIMARY KEY,
    idAlumno     INT     NOT NULL,
    fecha        DATE    NOT NULL,
    asistio      TINYINT NOT NULL,
    UNIQUE (idAlumno, fecha),
    FOREIGN KEY (idAlumno) REFERENCES Alumno (idAlumno)
);
