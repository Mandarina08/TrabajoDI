# 🏎️ Aplicación de Gestión de Karting

Aplicación de escritorio multiplataforma desarrollada en **C# / .NET** con **Avalonia UI** (patrón MVVM) para la gestión integral de una flota de karts. Permite dar de alta, consultar, filtrar, modificar y eliminar karts, integrando almacenamiento de datos en **PostgreSQL** e imágenes en **Dropbox** mediante flujos automatizados en **n8n**.

---

## ✨ Características principales

- **Alta de Karts:** Registro de nuevos karts (dorsal, modelo, categoría, horas de uso y estado) con subida directa de fotografía asociada al ID del vehículo.
- **Búsqueda y Filtrado en Tiempo Real:** Búsqueda dinámica por número de dorsal (admitiendo formato `#7` o `7`), modelo y estado operativo.
- **Modificación y Mantenimiento:** Actualización de datos técnicos, horas de uso y disponibilidad de cada kart.
- **Eliminación Segura:** Borrado de registros con diálogo de confirmación previa.
- **Carga Asíncrona de Imágenes:** Descarga en segundo plano de las fotografías almacenadas en Dropbox sin bloquear la interfaz de usuario.

---

## 🛠️ Stack Tecnológico

- **Frontend / Escritorio:** Avalonia UI (.NET 8 / C#)
- **Arquitectura:** MVVM con `CommunityToolkit.Mvvm`
- **Orquestación / Backend API:** n8n (Webhooks REST)
- **Base de Datos:** PostgreSQL
- **Almacenamiento de Archivos:** Dropbox API (App Folder `/karts/{id}/`)

---

## 📋 Requisitos Previos

Antes de ejecutar la aplicación, asegúrate de tener instalado y configurado lo siguiente:

1. **.NET SDK 8.0** o superior.
2. **IDE compatible:** Visual Studio 2022, JetBrains Rider o Visual Studio Code (con la extensión de C# Dev Kit).
3. **Instancia de n8n** activa con los webhooks importados y publicados:
   - `GET /webhook/obtenerKarts`
   - `POST /webhook/crearKart` (y endpoints de actualización/eliminación)
   - `POST /webhook/imagenesKart` (subida de imagen a Dropbox)
   - `GET /webhook/obtenerImagenKart?idKart={id}` (descarga de imagen desde Dropbox)
4. **Base de datos PostgreSQL** y credenciales **Dropbox OAuth2** configuradas en n8n.

---

## 🚀 Instrucciones de Ejecución

### 1. Clonar el repositorio

```bash
git clone [https://github.com/tu-usuario/AplicacionKarting.git](https://github.com/tu-usuario/AplicacionKarting.git)
cd AplicacionKarting
