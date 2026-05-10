# 🔔 Monitor de Bolsa de Trabajo - UTN FRGP

Programa en C# que monitorea la página de empleo y pasantías de la UTN FRGP y manda una notificación por **Telegram** cuando detecta cambios.

## ⚙️ Requisitos

- Windows 10 u 11
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- Una cuenta de Telegram

---

## 🚀 Configuración

### Paso 1 — Crear el bot de Telegram

1. Abrí Telegram y buscá **@BotFather**
2. Escribí `/newbot`
3. Seguí los pasos y copiá el **Token** que te da al final

### Paso 2 — Obtener tu Chat ID

1. Buscá tu bot en Telegram y escribile cualquier mensaje
2. Entrá a este link en el navegador (reemplazá TU_TOKEN):
   ```
   https://api.telegram.org/botTU_TOKEN/getUpdates
   ```
3. Copiá el número que aparece en `"chat":{"id": XXXXXXX}`

### Paso 3 — Configurar el programa

Abrí `Program.cs` y completá estas dos líneas:

```csharp
const string TELEGRAM_TOKEN   = "TU_TOKEN_AQUI";
const string TELEGRAM_CHAT_ID = "TU_CHAT_ID_AQUI";
```

---

## ▶️ Cómo ejecutarlo

```bash
dotnet run
```

Al arrancar te llega un mensaje de Telegram confirmando que está activo. Cada vez que la bolsa cambie recibís una notificación con el link directo.

---

## ⏰ Correrlo automáticamente al iniciar Windows

1. Compilá el proyecto:
   ```bash
   dotnet publish -c Release -r win-x64 --self-contained
   ```
2. El `.exe` queda en `bin\Release\net8.0\win-x64\publish\`
3. O usá el **Programador de tareas** de Windows con disparador "Al iniciar el sistema"

---

## 📁 Archivos

| Archivo | Descripción |
|---|---|
| `Program.cs` | Código principal |
| `MonitorTelegram.csproj` | Configuración del proyecto |
| `ultimo_contenido.txt` | Se crea automáticamente la primera vez |

---

## 📚 Conceptos aplicados

- `HttpClient` — requests HTTP para descargar páginas web
- `Regex` — limpieza y procesamiento de HTML
- `System.Text.Json` — serialización de JSON para la API de Telegram
- `async/await` — programación asincrónica
- Manejo de archivos con `File.ReadAllText` / `File.WriteAllText`

---
*Proyecto personal — Marina Rodriguez | UTN FRGP*
