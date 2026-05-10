using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

// =============================================
//   Monitor de Bolsa de Trabajo 
//   Autora: Marina Rodriguez
//   Notificación vía Telegram Bot
// =============================================

class Program
{
    // ── CONFIGURACIÓN ──────────────────────────
    // Reemplazá estos valores con los tuyos antes de correr el programa.
    // Instrucciones en el README.md
    const string URL_BOLSA         = "URL_MONITOREADA";
    const string ARCHIVO_CONTENIDO = "ultimo_contenido.txt";
    const int    INTERVALO_MINUTOS = 30; // cada cuánto chequea la página

    // Telegram — ver README para obtener estos valores
    const string TELEGRAM_TOKEN   = "TU_TOKEN_AQUI";
    const string TELEGRAM_CHAT_ID = "TU_CHAT_ID_AQUI";
    // ───────────────────────────────────────────

    static async Task Main(string[] args)
    {
        Console.WriteLine("===========================================");
        Console.WriteLine("  Monitor de Bolsa TRABAJO - Iniciado");
        Console.WriteLine($"  Revisando cada {INTERVALO_MINUTOS} minutos...");
        Console.WriteLine("  Presioná Ctrl+C para detener.");
        Console.WriteLine("===========================================\n");

        // Mensaje de inicio en Telegram
        await EnviarMensajeTelegram("✅ Monitor de Bolsa TRABAJO iniciado.\nTe aviso cuando haya novedades!");

        while (true)
        {
            await ChequearCambios();
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Próxima revisión en {INTERVALO_MINUTOS} minutos...\n");
            await Task.Delay(TimeSpan.FromMinutes(INTERVALO_MINUTOS));
        }
    }

    static async Task ChequearCambios()
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Revisando bolsa de trabajo...");

        try
        {
            // 1. Descargar contenido actual
            string? contenidoActual = await DescargarPagina(URL_BOLSA);
            if (contenidoActual == null) return;

            // 2. Limpiar HTML
            string textoActual = LimpiarHTML(contenidoActual);

            // 3. Comparar con contenido anterior
            string? contenidoAnterior = CargarContenidoAnterior();

            if (contenidoAnterior == null)
            {
                GuardarContenido(textoActual);
                Console.WriteLine("  Primera ejecución: contenido guardado como referencia.");
                return;
            }

            if (textoActual != contenidoAnterior)
            {
                Console.WriteLine("  ¡CAMBIO DETECTADO! Enviando notificación a Telegram...");
                GuardarContenido(textoActual);
                await EnviarMensajeTelegram(
                    $"🔔 *¡Bolsa de TRABAJO actualizada!*\n\n" +
                    $"Hay nuevas ofertas de trabajo o pasantías disponibles.\n\n" +
                    $"👉 [Ver bolsa de trabajo]({URL_BOLSA})\n\n" +
                    $"🕐 Detectado: {DateTime.Now:dd/MM/yyyy} a las {DateTime.Now:HH:mm} hs"
                );
            }
            else
            {
                Console.WriteLine("  Sin cambios.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Error inesperado: {ex.Message}");
        }
    }

    // ── DESCARGA ────────────────────────────────
    static async Task<string?> DescargarPagina(string url)
    {
        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
            return await client.GetStringAsync(url);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Error al descargar la página: {ex.Message}");
            return null;
        }
    }

    // ── LIMPIEZA DE HTML ─────────────────────────
    static string LimpiarHTML(string html)
    {
        html = System.Text.RegularExpressions.Regex.Replace(
            html, @"<script[^>]*>[\s\S]*?</script>", "",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        html = System.Text.RegularExpressions.Regex.Replace(
            html, @"<style[^>]*>[\s\S]*?</style>", "",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        html = System.Text.RegularExpressions.Regex.Replace(html, @"<[^>]+>", "");
        html = System.Text.RegularExpressions.Regex.Replace(html, @"\s+", " ").Trim();
        return html;
    }

    // ── PERSISTENCIA ─────────────────────────────
    static string? CargarContenidoAnterior()
    {
        if (!File.Exists(ARCHIVO_CONTENIDO)) return null;
        return File.ReadAllText(ARCHIVO_CONTENIDO);
    }

    static void GuardarContenido(string contenido)
    {
        File.WriteAllText(ARCHIVO_CONTENIDO, contenido);
    }

    // ── TELEGRAM ──────────────────────────────────
    static async Task EnviarMensajeTelegram(string mensaje)
    {
        try
        {
            using var client = new HttpClient();

            string url = $"https://api.telegram.org/bot{TELEGRAM_TOKEN}/sendMessage";

            var parametros = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(new
                {
                    chat_id    = TELEGRAM_CHAT_ID,
                    text       = mensaje,
                    parse_mode = "Markdown"
                }),
                Encoding.UTF8,
                "application/json"
            );

            var respuesta = await client.PostAsync(url, parametros);

            if (respuesta.IsSuccessStatusCode)
                Console.WriteLine("  Mensaje de Telegram enviado correctamente.");
            else
                Console.WriteLine($"  Error al enviar Telegram: {respuesta.StatusCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Error al enviar mensaje de Telegram: {ex.Message}");
        }
    }
}
