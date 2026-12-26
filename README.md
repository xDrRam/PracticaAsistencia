# Attendance Manager

[![Build](https://github.com/xDrRam/PracticaAsistencia/actions/workflows/build.yml/badge.svg)](https://github.com/xDrRam/PracticaAsistencia/actions/workflows/build.yml)

A Windows desktop app to take class attendance, built with C#, Windows Forms and MySQL. It started as a university assignment.

## Features

- **Import students from Excel.** Rows are inserted in groups of 50 on separate threads, and repeated student numbers are skipped.
- **Take attendance quickly.** Type or scan a student number and press Enter to mark that student present. Each change is saved in the background, so the window does not freeze.
- **See the totals.** Present and absent students are counted and colored green or red.
- **Manage subjects.** Add, edit and delete them.
- **Back up and restore** the database with two scripts.

## Run it

You need Windows, the .NET 10 SDK and Docker. In PowerShell:

```powershell
cd Asistencia
copy .env.example .env      # then choose your own passwords in .env
docker compose up -d
$env:ASISTENCIA_DB = "server=localhost;user=andres;password=YOUR_MYSQL_PASSWORD;database=asistencia_db"
dotnet run --project Asistencia.csproj
```

`init.sql` creates the tables the first time the database starts.

The Excel file needs a header row and these columns: student number, first name, first surname, second surname.

## Backups

From the `Asistencia` folder, in Git Bash:

```bash
bash backup.sh                      # saves a file in backups/
bash upload.sh                      # restores the newest backup
bash upload.sh backups/file.sql     # restores a specific backup
```

Restoring replaces the current data.

## Known limits

- Attendance is saved per student and day, not per subject.
- The teacher menu, the subject search box and the button to add a single student do nothing yet.
