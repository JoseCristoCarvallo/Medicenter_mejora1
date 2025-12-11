# MediCenter - Mejora del Sistema de Diagnóstico con IA

## Resumen de Cambios Implementados

Se ha mejorado exitosamente el sistema de diagnóstico de MediCenter integrando la API de Gemini 2.0 Flash para proporcionar diagnósticos más precisos y detallados.

---

## Cambios Realizados

### 1. **Nuevo Flujo de Diagnóstico**

**ANTES:**
- Paciente selecciona hospital
- Paciente selecciona síntomas de una lista predefinida (FormIngresarSintomas)
- Sistema ejecuta cuestionario del árbol de decisiones
- Se muestra diagnóstico básico del Naive Bayes

**AHORA:**
- Paciente selecciona hospital
- **NUEVO:** Pantalla de bienvenida al hospital (FormBienvenidaHospital)
- Sistema ejecuta cuestionario del árbol de decisiones (Naive Bayes)
- **NUEVO:** Paciente describe manualmente su malestar en un campo de texto
- **NUEVO:** Gemini 2.0 Flash analiza: cuestionario + descripción manual
- Se muestra diagnóstico mejorado por IA

---

## Archivos Nuevos Creados

### 1. **GeminiService.cs**
- Servicio para interactuar con la API de Gemini 2.0 Flash
- Combina resultados del Naive Bayes con la descripción del paciente
- Genera diagnósticos mejorados con formato profesional

**Ubicación:** `C:\Users\USUARIO\Desktop\MediCenter_Finished\GeminiService.cs`

### 2. **FormBienvenidaHospital.cs**
- Pantalla de bienvenida al hospital seleccionado
- Muestra información del hospital antes del cuestionario
- Proporciona contexto al paciente sobre el proceso

**Ubicación:** `C:\Users\USUARIO\Desktop\MediCenter_Finished\FormBienvenidaHospital.cs`

---

## Archivos Modificados

### 1. **FormDiagnostico.cs**
- Se agregó panel de descripción manual después del cuestionario
- Se integró llamada asíncrona a Gemini API
- Se mejoró la visualización del diagnóstico final
- Se registran todas las respuestas del cuestionario para enviar a Gemini

### 2. **FormSeleccionarHospital.cs**
- Ahora abre FormBienvenidaHospital en lugar de FormIngresarSintomas
- Flujo más intuitivo y profesional

### 3. **WC_MediCenter.csproj**
- Se agregó compilación de GeminiService.cs
- Se agregó compilación de FormBienvenidaHospital.cs
- Se removió FormIngresarSintomas (ya no se usa)

---

## Archivo Eliminado

- **FormIngresarSintomas.cs** - Ya no es necesario, el flujo ahora va directo al cuestionario

---

## IMPORTANTE: Configuración de la API Key de Gemini

### Paso 1: Obtener tu API Key GRATIS

1. Ve a: **https://makersuite.google.com/app/apikey**
2. Inicia sesión con tu cuenta de Google
3. Haz clic en "Create API Key"
4. Copia tu API Key

### Paso 2: Configurar la API Key en el código

Abre el archivo: **`FormDiagnostico.cs`**

Busca la línea **237** (aproximadamente):

```csharp
string apiKey = "TU_API_KEY_AQUI"; // <<<< CAMBIAR POR TU API KEY
```

Reemplaza `"TU_API_KEY_AQUI"` por tu API Key real:

```csharp
string apiKey = "AIzaSyXXXXXXXXXXXXXXXXXXXXXXXXXXXXX"; // Tu API Key real
```

### Paso 3: Compilar y ejecutar

```bash
dotnet build
dotnet run
```

---

## Funcionamiento del Sistema Mejorado

### 1. **Cuestionario Naive Bayes (Se mantiene)**
El sistema sigue usando el árbol de decisiones original con preguntas de Sí/No para:
- ¿Tiene fiebre?
- ¿Tiene tos persistente?
- ¿Tiene náuseas?
- etc.

### 2. **Descripción Manual del Paciente (NUEVO)**
Después del cuestionario, el paciente puede escribir libremente:
- Cómo se siente exactamente
- Síntomas adicionales no cubiertos por el cuestionario
- Contexto adicional (ej: "empecé a sentirme mal después de comer mariscos")
- Intensidad de los síntomas

### 3. **Análisis con Gemini (NUEVO)**
Gemini recibe:
- **Respuestas del cuestionario** (ej: "¿Tiene fiebre? SÍ")
- **Diagnóstico preliminar Naive Bayes** (ej: "CRÍTICO: Posible neumonía")
- **Descripción manual del paciente** (ej: "Me duele mucho el pecho al respirar...")

Y genera un diagnóstico mejorado que incluye:
- **Nivel de urgencia** (CRÍTICO/MODERADO/LEVE)
- **Diagnóstico mejorado** más preciso
- **Posibles condiciones** (lista de hasta 3 enfermedades)
- **Recomendaciones** específicas
- **Acción inmediata** (si debe ir de urgencia o puede esperar)

---

## Ejemplo de Salida Mejorada

**ANTES (Solo Naive Bayes):**
```
CRÍTICO: Posible neumonía, COVID-19 o bronquitis severa.
Consulte médico inmediatamente.
```

**AHORA (Naive Bayes + Gemini):**
```
CRÍTICO

Basándose en sus respuestas y descripción, presenta un cuadro respiratorio agudo
que requiere atención médica inmediata.

POSIBLES CONDICIONES:
- Neumonía bacteriana o viral
- COVID-19 u otra infección respiratoria severa
- Bronquitis aguda complicada

RECOMENDACIONES:
- Acuda INMEDIATAMENTE a urgencias
- No se automedique
- Mantenga reposo absoluto
- Use mascarilla si va a salir
- Mantenga hidratación constante

ACCIÓN INMEDIATA:
Debe buscar atención médica de urgencia en las próximas 2 horas.
El dolor en el pecho al respirar es una señal de alarma que no debe
ignorarse.
```

---

## Beneficios de la Mejora

1. **Diagnósticos más precisos**: Combina lógica del árbol de decisiones con IA avanzada
2. **Mejor experiencia de usuario**: Flujo más natural y profesional
3. **Información contextual**: El paciente puede expresarse libremente
4. **Recomendaciones claras**: Gemini proporciona pasos específicos a seguir
5. **Detección de urgencias**: Mejor identificación de casos críticos
6. **Mantiene compatibilidad**: Si no hay API key, sigue funcionando con Naive Bayes

---

## Notas Técnicas

- **API Gemini 2.0 Flash**: Modelo rápido y gratuito de Google
- **Sin autenticación compleja**: Solo necesitas una API key
- **Límite gratuito**: 60 requests por minuto
- **Timeout**: 30 segundos por request
- **Fallback automático**: Si Gemini falla, usa diagnóstico Naive Bayes

---

## Solución de Problemas

### "Error al contactar con Gemini API: 401"
- Tu API key es inválida o expiró
- Genera una nueva en: https://makersuite.google.com/app/apikey

### "Error al contactar con Gemini API: 429"
- Has excedido el límite de requests gratuitos
- Espera 1 minuto e intenta de nuevo

### "Error al contactar con Gemini API: Timeout"
- Problemas de conexión a internet
- El servidor está tardando mucho, intenta de nuevo

### El diagnóstico no se ve completo
- El panel de resultado tiene scroll, desplázate hacia abajo

---

## Próximas Mejoras Sugeridas

1. **Caché de diagnósticos**: Guardar respuestas de Gemini para casos similares
2. **Historial mejorado**: Guardar también la descripción manual del paciente
3. **Análisis de imágenes**: Permitir que el paciente suba fotos (ej: erupciones)
4. **Multilenguaje**: Traducir diagnósticos automáticamente
5. **Estadísticas**: Dashboard de diagnósticos más comunes

---

## Contacto y Soporte

Si tienes problemas con la integración, verifica:
1. Que tu API key esté correctamente configurada
2. Que tengas conexión a internet
3. Que el proyecto compile sin errores: `dotnet build`

**Desarrollado con:** .NET 8.0, Windows Forms, Gemini 2.0 Flash API

---

**¡El sistema está listo para usar!** 🎉
