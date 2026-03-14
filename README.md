# Laboratorio de Seguridad en Base de Datos: SQL Injection

Este proyecto es un entorno de laboratorio diseñado para demostrar las vulnerabilidades de **Inyección SQL (SQLi)** en aplicaciones .NET y cómo mitigarlas utilizando **Consultas Parametrizadas**.

## Estructura del Proyecto

El repositorio contiene dos versiones de la misma aplicación:

1.  **Vulnerable App**: Implementación insegura que utiliza concatenación de cadenas para construir consultas SQL.
2.  **Secure App**: Implementación corregida que utiliza parámetros de `@username` y `@password` para neutralizar intentos de inyección.

Cada aplicación cuenta con su propia instancia aislada de **SQL Server 2022**.

## Requisitos Previos

*   [Docker Desktop](https://www.docker.com/products/docker-desktop/) instalado y en ejecución.
*   PowerShell (Sugerido para Windows 11).

## Instrucciones de Inicio Rápido

Para levantar todo el entorno de laboratorio (las 2 apps y las 2 bases de datos), ejecute el siguiente comando en la raíz del proyecto:

```powershell
docker-compose up --build
```

Una vez que los contenedores estén listos y las bases de datos inicializadas (puedes verificar los logs de "Database initialized successfully"), las aplicaciones estarán disponibles en:

*   **Vulnerable App**: [http://localhost:19888](http://localhost:19888)
*   **Secure App**: [http://localhost:19889](http://localhost:19889)

---

## Guía de Pruebas

### 1. Aplicación Vulnerable (`:19888`)

Esta aplicación es susceptible a ataques de inyección SQL.

**Prueba de Concepto (Login Bypass):**
Intenta ingresar con las siguientes credenciales en el formulario de login:
*   **Username**: `admin' --`
*   **Password**: (Cualquier cosa)

**¿Qué sucede?**
La consulta resultante en el código es:
`SELECT Username, SecretInfo FROM Users WHERE Username = 'admin' --' AND Password = '...'`
El `--` comenta el resto de la consulta, permitiendo el acceso sin conocer la contraseña.

### 2. Aplicación Segura (`:19889`)

Esta aplicación utiliza **Consultas Parametrizadas**, lo que impide que el motor de SQL interprete la entrada del usuario como comandos.

**Prueba de Mitigación:**
Intenta el mismo ataque anterior (`admin' --`).

**¿Qué sucede?**
El sistema fallará al autenticar o devolverá un error controlado. El motor de base de datos trata el valor `'admin' --'` como una cadena literal completa, buscando un usuario que se llame exactamente así, en lugar de ejecutar el comentario.

---

## Detalles Técnicos

| Componente | Puerto Externo | Contenedor |
| :--- | :--- | :--- |
| Vulnerable Web App | 19888 | `vulnerable-app-container` |
| Vulnerable DB (MSSQL) | 1433 | `vulnerable-db-container` |
| Secure Web App | 19889 | `secure-app-container` |
| Secure DB (MSSQL) | 1434 | `secure-db-container` |

### Credenciales de Base de Datos (SA)
*   **Password**: `Your_Strong_Password123!`
*   **Trust Server Certificate**: `True`

## Detener el Entorno

Para apagar los servicios y limpiar los contenedores:

```powershell
docker-compose down
```
