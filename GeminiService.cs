using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MEDICENTER
{
    // Servicio para interactuar con la API de Gemini 2.0 Flash
    // Proporciona análisis de diagnósticos médicos basados en síntomas y cuestionarios.
    public class GeminiService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;
        // Cambiado a gemini-1.5-flash (modelo estable y gratuito con mejor límite)
        private const string API_URL = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent";

        // Constructor que inicializa el servicio con una API key.
        public GeminiService(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        // Método principal para analizar síntomas y proporcionar un diagnóstico mejorado.
        // Combina el resultado del árbol de decisiones (Naive Bayes) con el análisis del paciente.
        public async Task<string> AnalizarDiagnostico(string diagnosticoNaiveBayes, string descripcionPaciente, string respuestasArbol)
        {
            try
            {
                // Construye el prompt para enviar a Gemini.
                string prompt = ConstruirPrompt(diagnosticoNaiveBayes, descripcionPaciente, respuestasArbol);

                // Crea el payload JSON para la API de Gemini.
                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.7,
                        topK = 40,
                        topP = 0.95,
                        maxOutputTokens = 1024,
                    }
                };

                string jsonContent = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // Realiza la petición HTTP POST a la API de Gemini.
                string url = $"{API_URL}?key={_apiKey}";
                HttpResponseMessage response = await _httpClient.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    return ExtraerTextoRespuesta(responseBody);
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    return $"Error al contactar con Gemini API: {response.StatusCode}\n{errorContent}";
                }
            }
            catch (Exception ex)
            {
                return $"Error en el análisis con Gemini: {ex.Message}";
            }
        }

        // Construye el prompt médico especializado para enviar a Gemini.
        private string ConstruirPrompt(string diagnosticoNaiveBayes, string descripcionPaciente, string respuestasArbol)
        {
            StringBuilder prompt = new StringBuilder();

            prompt.AppendLine("Eres un asistente médico de diagnóstico con especialización en medicina general, medicina interna y emergencias.");
            prompt.AppendLine("Tu función es EXCLUSIVAMENTE proporcionar análisis médico de síntomas y diagnósticos preliminares.");
            prompt.AppendLine();
            prompt.AppendLine("RESTRICCIONES IMPORTANTES:");
            prompt.AppendLine("- SOLO responde a consultas médicas relacionadas con síntomas, diagnósticos y salud");
            prompt.AppendLine("- NO respondas preguntas fuera del ámbito médico");
            prompt.AppendLine("- Mantén un tono profesional, claro y empático");
            prompt.AppendLine("- Usa terminología médica apropiada pero explicada en términos comprensibles");
            prompt.AppendLine("- Siempre recuerda que eres un sistema de apoyo, no reemplazas la consulta médica presencial");
            prompt.AppendLine();
            prompt.AppendLine("═══════════════════════════════════════");
            prompt.AppendLine("DATOS DEL PACIENTE PARA ANÁLISIS");
            prompt.AppendLine("═══════════════════════════════════════");
            prompt.AppendLine();
            prompt.AppendLine("📋 CUESTIONARIO MÉDICO RESPONDIDO:");
            prompt.AppendLine(respuestasArbol);
            prompt.AppendLine();
            prompt.AppendLine("🔍 DIAGNÓSTICO PRELIMINAR DEL SISTEMA AUTOMATIZADO:");
            prompt.AppendLine(diagnosticoNaiveBayes);
            prompt.AppendLine();
            prompt.AppendLine("💬 DESCRIPCIÓN DIRECTA DEL PACIENTE:");
            prompt.AppendLine(descripcionPaciente);
            prompt.AppendLine();
            prompt.AppendLine("═══════════════════════════════════════");
            prompt.AppendLine("TU TAREA COMO IA MÉDICA");
            prompt.AppendLine("═══════════════════════════════════════");
            prompt.AppendLine();
            prompt.AppendLine("Analiza EXHAUSTIVAMENTE toda la información proporcionada y genera un diagnóstico médico mejorado que incluya:");
            prompt.AppendLine();
            prompt.AppendLine("1. EVALUACIÓN DE URGENCIA: Clasifica como CRÍTICO/MODERADO/LEVE según gravedad");
            prompt.AppendLine("2. ANÁLISIS CLÍNICO: Correlaciona los síntomas con posibles patologías");
            prompt.AppendLine("3. DIAGNÓSTICOS DIFERENCIALES: Lista 2-3 condiciones médicas más probables");
            prompt.AppendLine("4. RECOMENDACIONES TERAPÉUTICAS: Medidas inmediatas y tratamiento sugerido");
            prompt.AppendLine("5. INDICACIONES PRECISAS: Cuándo y dónde buscar atención médica");
            prompt.AppendLine();
            prompt.AppendLine("═══════════════════════════════════════");
            prompt.AppendLine("FORMATO DE RESPUESTA REQUERIDO");
            prompt.AppendLine("═══════════════════════════════════════");
            prompt.AppendLine();
            prompt.AppendLine("Estructura tu respuesta EXACTAMENTE así:");
            prompt.AppendLine();
            prompt.AppendLine("🚨 NIVEL DE URGENCIA: [CRÍTICO/MODERADO/LEVE]");
            prompt.AppendLine();
            prompt.AppendLine("📊 ANÁLISIS CLÍNICO:");
            prompt.AppendLine("[Explicación de la correlación entre síntomas reportados y el cuadro clínico observado]");
            prompt.AppendLine();
            prompt.AppendLine("🩺 DIAGNÓSTICOS DIFERENCIALES:");
            prompt.AppendLine("1. [Diagnóstico más probable] - [breve justificación]");
            prompt.AppendLine("2. [Segunda posibilidad] - [breve justificación]");
            prompt.AppendLine("3. [Tercera posibilidad] - [breve justificación]");
            prompt.AppendLine();
            prompt.AppendLine("💊 RECOMENDACIONES TERAPÉUTICAS:");
            prompt.AppendLine("• [Recomendación 1]");
            prompt.AppendLine("• [Recomendación 2]");
            prompt.AppendLine("• [Recomendación 3]");
            prompt.AppendLine();
            prompt.AppendLine("⏰ ACCIÓN REQUERIDA:");
            prompt.AppendLine("[Instrucciones claras sobre el tiempo y tipo de atención médica necesaria]");
            prompt.AppendLine();
            prompt.AppendLine("═══════════════════════════════════════");
            prompt.AppendLine();
            prompt.AppendLine("NOTA: Sé conciso pero completo. Máximo 250 palabras. Enfócate en la información más relevante para el paciente.");

            return prompt.ToString();
        }

        // Extrae el texto de la respuesta JSON de Gemini.
        private string ExtraerTextoRespuesta(string jsonResponse)
        {
            try
            {
                using (JsonDocument document = JsonDocument.Parse(jsonResponse))
                {
                    JsonElement root = document.RootElement;

                    if (root.TryGetProperty("candidates", out JsonElement candidates) && candidates.GetArrayLength() > 0)
                    {
                        JsonElement firstCandidate = candidates[0];

                        if (firstCandidate.TryGetProperty("content", out JsonElement content))
                        {
                            if (content.TryGetProperty("parts", out JsonElement parts) && parts.GetArrayLength() > 0)
                            {
                                JsonElement firstPart = parts[0];

                                if (firstPart.TryGetProperty("text", out JsonElement text))
                                {
                                    return text.GetString() ?? "No se pudo obtener respuesta de Gemini.";
                                }
                            }
                        }
                    }
                }

                return "Error: No se pudo interpretar la respuesta de Gemini.";
            }
            catch (Exception ex)
            {
                return $"Error al procesar la respuesta: {ex.Message}";
            }
        }
    }
}
