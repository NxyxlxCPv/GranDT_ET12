# Restauración del respaldo `backup/torneo.sql`

Este documento registra la comprobación de restauración del respaldo de la base
`GranDT_ET12` en una base temporal vacía llamada `GranDT_ET12_test`.

## 1. Entorno utilizado

- Sistema operativo: Windows.
- MySQL Server: 8.0.46 (`C:\Program Files\MySQL\MySQL Server 8.0\bin`).
- SDK de .NET: 10.0.401.
- Respaldo: `backup/torneo.sql` (8.099 bytes, respaldo de **solo datos/filas**).
- Base temporal: `GranDT_ET12_test`.

La instancia MySQL local no tenía disponible la credencial de `root` configurada
en el proyecto, por lo que la comprobación se realizó sobre una instancia
temporal aislada de MySQL 8.0.46 en `127.0.0.1:33308` (y anteriormente `33307`),
inicializada con `--initialize-insecure`. Los comandos de creación, importación
y verificación son los mismos que se usan contra la instancia local; solo cambian
el host y el puerto.

## 2. Advertencia sobre datos personales

Antes de restaurar se revisó el contenido de `backup/torneo.sql`. El respaldo
incluye únicamente inserciones de datos (`INSERT INTO`):

- Un registro en la tabla `Usuario` con nombre, apellido, correo y fecha de
  nacimiento que parecen corresponder a una persona real.
- Un hash SHA-256 en el campo `Password` de ese mismo registro.
- Los nombres y fechas de nacimiento de futbolistas profesionales en la tabla
  `Futbolista` (datos públicos).

No se encontraron contraseñas de servidor ni cadenas de conexión dentro del
respaldo. Antes de publicar o compartir el respaldo se recomienda reemplazar los
datos del usuario por valores ficticios y cambiar el hash por el de una
contraseña de ejemplo.

## 3. Comandos ejecutados

### 3.1. Crear la base y la estructura previa (`00 DDL.sql` y `02 Triggers.sql`)

Como `backup/torneo.sql` contiene **únicamente datos** (sin `CREATE TABLE`,
vistas, triggers, funciones, procedimientos ni eventos), primero se debe crear
la estructura ejecutando `scripts/00 DDL.sql` y `scripts/02 Triggers.sql`:

```powershell
$mysql = 'C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe'

& $mysql --no-defaults --host=127.0.0.1 --port=33308 --user=root `
    --default-character-set=utf8mb4 `
    --execute="source C:/Repos/GranDT_ET12/scripts/00 DDL.sql"

& $mysql --no-defaults --host=127.0.0.1 --port=33308 --user=root `
    --default-character-set=utf8mb4 GranDT_ET12 `
    --execute="source C:/Repos/GranDT_ET12/scripts/02 Triggers.sql"
```

Equivalente contra la instancia local:

```powershell
& $mysql -u root -p --default-character-set=utf8mb4 --execute="source C:/Repos/GranDT_ET12/scripts/00 DDL.sql"
& $mysql -u root -p --default-character-set=utf8mb4 GranDT_ET12 --execute="source C:/Repos/GranDT_ET12/scripts/02 Triggers.sql"
```

### 3.2. Importar el respaldo de datos

```powershell
& $mysql --no-defaults --host=127.0.0.1 --port=33308 --user=root `
    --default-character-set=utf8mb4 GranDT_ET12 `
    --execute="source C:/Repos/GranDT_ET12/backup/torneo.sql"
```

Equivalente contra la instancia local:

```powershell
& $mysql -u root -p --default-character-set=utf8mb4 GranDT_ET12 `
    --execute="source C:/Repos/GranDT_ET12/backup/torneo.sql"
```

También se puede usar la redirección desde `cmd.exe`:

```bat
"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -p GranDT_ET12 < backup\torneo.sql
```

### 3.3. Verificar tablas, registros y triggers

```powershell
& $mysql --no-defaults --host=127.0.0.1 --port=33308 --user=root `
    --default-character-set=utf8mb4 --table GranDT_ET12 `
    --execute="SHOW TABLES; SELECT 'DetallePlantilla' AS Tabla, COUNT(*) AS Registros FROM DetallePlantilla UNION ALL SELECT 'Equipo', COUNT(*) FROM Equipo UNION ALL SELECT 'Futbolista', COUNT(*) FROM Futbolista UNION ALL SELECT 'Plantilla', COUNT(*) FROM Plantilla UNION ALL SELECT 'PuntuacionFecha', COUNT(*) FROM PuntuacionFecha UNION ALL SELECT 'Usuario', COUNT(*) FROM Usuario; SHOW TRIGGERS;"
```

## 4. Resultados obtenidos

La importación terminó con código de salida `0` y quedaron cargados los datos
sobre las 6 tablas creadas por `scripts/00 DDL.sql`:

| Tabla              | Registros |
| ------------------ | --------: |
| `DetallePlantilla` |         0 |
| `Equipo`           |         5 |
| `Futbolista`       |        73 |
| `Plantilla`        |         0 |
| `PuntuacionFecha`  |         0 |
| `Usuario`          |         1 |

`SHOW TRIGGERS` devolvió los 4 triggers creados por `scripts/02 Triggers.sql`,
todos `BEFORE INSERT`:

| Trigger                    | Tabla              | Momento         |
| -------------------------- | ------------------ | --------------- |
| `BIDetallePlantillaLimite` | `detalleplantilla` | `BEFORE INSERT` |
| `BIFlimit`                 | `futbolista`       | `BEFORE INSERT` |
| `BITlimit`                 | `futbolista`       | `BEFORE INSERT` |
| `befInsPuntuacionChk`      | `puntuacionfecha`  | `BEFORE INSERT` |

## 5. Limpieza

Finalizada la comprobación se detuvo y eliminó la instancia temporal aislada:

```powershell
& 'C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqladmin.exe' `
    --no-defaults --host=127.0.0.1 --port=33308 --user=root shutdown
```

## 6. Observaciones

- El respaldo `backup/torneo.sql` contiene **únicamente inserciones de filas
  (`INSERT INTO`)** y **no incluye** sentencias `CREATE DATABASE`, `USE`,
  `DROP TABLE`, `CREATE TABLE`, `CREATE VIEW`, triggers, funciones,
  procedimientos ni eventos. Por eso la base de destino debe tener su esquema
  creado previamente con `scripts/00 DDL.sql` antes de importarlo.
- Para generar un nuevo respaldo de **solo datos** con `mysqldump`, usar:

```powershell
& 'C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqldump.exe' -u root -p `
    --no-create-info --no-create-db --skip-triggers --skip-routines --skip-events `
    --single-transaction --default-character-set=utf8mb4 `
    --result-file=backup\torneo.sql GranDT_ET12
```

Detalle de los flags utilizados:
- `--no-create-info` (`-t`): omite sentencias de creación/borrado de tablas y vistas (`CREATE TABLE`, `DROP TABLE`, `CREATE VIEW`).
- `--no-create-db` (`-n`): evita generar `CREATE DATABASE` y `USE`.
- `--skip-triggers`: desactiva el volcado de triggers (en `mysqldump` viene activado por defecto).
- `--skip-routines`: evita exportar funciones y procedimientos almacenados.
- `--skip-events`: evita exportar eventos programados.
- `--result-file=backup\torneo.sql`: escribe el archivo directamente en UTF-8 evitando problemas de codificación de la redirección `>` en PowerShell.
