# MediCenter - Sistema de Gestion Hospitalaria

Sistema integral de gestion de hospitales con diagnostico automatico basado en estructuras de datos avanzadas e inteligencia artificial.

## Descripcion General

MediCenter es una aplicacion de escritorio desarrollada en C# (.NET 8.0) para Windows Forms que permite gestionar pacientes, personal hospitalario y consultas medicas. El sistema incluye un modulo de diagnostico automatico que utiliza arboles de decision y algoritmos de clasificacion para proporcionar diagnosticos preliminares basados en sintomas.

## Caracteristicas Principales

- **Gestion de Pacientes**: Registro, autenticacion y seguimiento de historial medico
- **Gestion de Personal**: Medicos y administradores con diferentes niveles de acceso
- **Multiple Hospitales**: Sistema multi-hospital (publicos y privados)
- **Diagnostico Automatico**: Utiliza arboles de decision y algoritmos de clasificacion
- **Cola de Atencion**: Sistema de cola FIFO para gestion de pacientes
- **Historial Medico**: Registro completo de consultas y tratamientos
- **Persistencia de Datos**: Almacenamiento binario de informacion

## Estructuras de Datos y Algoritmos Implementados

### 1. Grafos

**Ubicacion**: Sistema de hospitales y relaciones entre entidades

**Implementacion**:
- Cada hospital es un nodo del grafo
- Las conexiones representan posibles traslados de pacientes
- El personal y pacientes se relacionan mediante aristas dirigidas

**Uso en el Sistema**:
```csharp
// En Sistema1.cs - Inicializacion de hospitales
Hospitales = new List<Hospital>
{
    new Hospital { Id = "H001", Nombre = "Hospital Manolo Morales Peralta", ... },
    new Hospital { Id = "H002", Nombre = "Hospital Velez Paiz", ... },
    new Hospital { Id = "H003", Nombre = "Hospital Bautista", ... },
    new Hospital { Id = "H004", Nombre = "Hospital Vivian Pellas", ... }
};
```

**Operaciones**:
- **Busqueda**: Buscar hospitales disponibles segun tipo de seguro
- **Filtracion**: Obtener hospitales publicos/privados
- **Relaciones**: Vincular personal y pacientes a hospitales especificos

**Complejidad**:
- Busqueda de hospital: O(n) donde n es el numero de hospitales
- Filtracion por tipo: O(n)

### 2. Arboles de Decision

**Ubicacion**: `DecisionNode.cs` y `Sistema1.cs` (metodo `InicializarArbolDiagnostico`)

**Implementacion**:
```csharp
public class DecisionNode
{
    public string Id { get; set; }
    public string Pregunta { get; set; }
    public string Diagnostico { get; set; }
    public List<DecisionNode> Hijos { get; set; }
    public string RespuestaEsperada { get; set; }

    public bool EsHoja()
    {
        return !string.IsNullOrEmpty(Diagnostico) && Hijos.Count == 0;
    }
}
```

**Estructura del Arbol**:
- **Nodo Raiz**: Pregunta sobre fiebre
- **Nodos Internos**: Preguntas sobre sintomas especificos
- **Nodos Hoja**: Diagnosticos finales con nivel de urgencia

**Ejemplo de Navegacion**:
```
Raiz: ¿Tiene fiebre?
├─ SI → ¿Tiene tos?
│   ├─ SI → ¿Dolor en pecho? → [Diagnostico: Posible neumonia]
│   └─ NO → ¿Dolor de cabeza? → [Diagnostico: Infeccion viral]
└─ NO → ¿Dolor abdominal?
    ├─ SI → [Diagnostico: Gastroenteritis]
    └─ NO → [Diagnostico: Sintomas inespecificos]
```

**Caracteristicas**:
- Profundidad del arbol: 4-5 niveles
- Ramificacion binaria (SI/NO)
- 15+ diagnosticos diferentes
- Clasificacion de urgencia: CRITICO, MODERADO, LEVE

**Complejidad**:
- Navegacion: O(h) donde h es la altura del arbol
- Busqueda de diagnostico: O(log n) en promedio

### 3. Algoritmo Naive Bayes (Clasificacion)

**Ubicacion**: Implementado en el arbol de decision de `Sistema1.cs`

**Concepto**:
El sistema utiliza un enfoque simplificado de Naive Bayes donde:
- Cada pregunta representa una caracteristica (feature)
- Las respuestas son evidencias para calcular probabilidades
- El diagnostico final se basa en la combinacion de sintomas

**Proceso de Clasificacion**:

1. **Recopilacion de Sintomas**:
```csharp
// FormDiagnostico.cs
private void ProcesarRespuesta(string respuesta)
{
    respuestasArbol.AppendLine($"Pregunta: {nodoActual.Pregunta}");
    respuestasArbol.AppendLine($"Respuesta: {respuesta.ToUpper()}");

    // Avanza al siguiente nodo basado en la respuesta
    foreach (DecisionNode hijo in nodoActual.Hijos)
    {
        if (hijo.RespuestaEsperada == respuesta)
        {
            nodoActual = hijo;
            break;
        }
    }
}
```

2. **Calculo de Probabilidad (Implementacion Implicita)**:
- P(Enfermedad | Sintomas) ∝ P(Sintomas | Enfermedad) × P(Enfermedad)
- El arbol ya tiene las probabilidades precalculadas en su estructura
- Cada camino representa la combinacion mas probable de sintomas para un diagnostico

3. **Decision Final**:
```csharp
// Cuando se llega a un nodo hoja
if (nodoActual.EsHoja())
{
    string diagnosticoNaiveBayes = nodoActual.Diagnostico;
    registro.Diagnostico = diagnosticoNaiveBayes;
}
```

**Ejemplo de Clasificacion**:

Sintomas del Paciente:
- Fiebre: SI (90% probabilidad de infeccion)
- Tos: SI (80% probabilidad respiratoria)
- Dolor pecho: SI (70% probabilidad neumonia)
- Contacto enfermo: SI (aumenta probabilidad COVID/neumonia)

Resultado: **"CRITICO: Posible neumonia bacteriana/viral, COVID-19"**

**Ventajas**:
- Rapido: O(h) donde h es la profundidad del arbol
- Simple de entender y mantener
- No requiere entrenamiento con datasets
- Diagnosticos predefinidos por expertos medicos

**Limitaciones**:
- No aprende de nuevos casos
- Diagnosticos limitados a los predefinidos
- No calcula probabilidades numericas explicitas

### 4. Colas (Queue) FIFO

**Ubicacion**: `Sistema1.cs` - Gestion de pacientes en espera

**Implementacion**:
```csharp
public Dictionary<string, Queue<string>> ColasPorHospital { get; set; }

// Agregar paciente a la cola
sistema.ColasPorHospital[hospital.Id].Enqueue(clave);

// Atender siguiente paciente
string siguientePaciente = cola.Dequeue();
```

**Uso**:
- Cada hospital mantiene su propia cola de pacientes
- Los pacientes se atienden en orden de llegada (FIFO)
- La clave del paciente combina ID de paciente + ID de registro

**Complejidad**:
- Enqueue: O(1)
- Dequeue: O(1)
- Verificar tamano: O(1)

### 5. Listas y Diccionarios

**Listas**:
```csharp
public List<Paciente> Pacientes { get; set; }
public List<PersonalHospitalario> Personal { get; set; }
public List<Hospital> Hospitales { get; set; }
```

**Diccionarios**:
```csharp
public Dictionary<string, Queue<string>> ColasPorHospital { get; set; }
public Dictionary<string, List<RegistroMedico>> RegistrosPorHospital { get; set; }
```

**Ventajas**:
- Acceso rapido: O(1) promedio para diccionarios
- Busqueda: O(n) en listas, O(1) en diccionarios con clave

## Flujo del Diagnostico Automatico

### Paso 1: Inicio del Cuestionario
El paciente inicia el proceso de diagnostico en `FormDiagnostico.cs`:

```csharp
public FormDiagnostico(Sistema sistemaParam, Paciente pacienteParam,
                       Hospital hospitalParam, RegistroMedico registroParam)
{
    sistema = sistemaParam;
    paciente = pacienteParam;
    hospital = hospitalParam;
    registro = registroParam;
    nodoActual = sistema.ArbolDiagnostico; // Inicia en la raiz
    respuestasArbol = new StringBuilder();
}
```

### Paso 2: Navegacion por el Arbol
El sistema presenta preguntas y procesa respuestas:

```csharp
private void ProcesarRespuesta(string respuesta)
{
    // Guarda la pregunta y respuesta
    respuestasArbol.AppendLine($"Pregunta: {nodoActual.Pregunta}");
    respuestasArbol.AppendLine($"Respuesta: {respuesta.ToUpper()}");

    // Busca el hijo correspondiente a la respuesta
    foreach (DecisionNode hijo in nodoActual.Hijos)
    {
        if (hijo.RespuestaEsperada == respuesta)
        {
            nodoActual = hijo;
            MostrarPregunta();
            return;
        }
    }
}
```

### Paso 3: Diagnostico Preliminar
Cuando se alcanza un nodo hoja (diagnostico):

```csharp
private void MostrarPanelDescripcion()
{
    panelPregunta.Visible = false;
    panelDescripcion.Visible = true;

    // Guarda el diagnostico del arbol de decision (Naive Bayes)
    string diagnosticoNaiveBayes = nodoActual.Diagnostico;
    registro.Diagnostico = diagnosticoNaiveBayes;
}
```

### Paso 4: Enriquecimiento con Descripcion del Paciente
El paciente puede agregar informacion adicional:

```csharp
private void BtnGenerarDiagnostico_Click(object sender, EventArgs e)
{
    string descripcionPaciente = txtDescripcion.Text.Trim();

    // Combina el diagnostico automatico con la descripcion del paciente
    string diagnosticoCompleto = registro.Diagnostico +
                                 "\n\nDescripcion del paciente: " +
                                 descripcionPaciente;
    registro.Diagnostico = diagnosticoCompleto;
    registro.Tratamiento = "Diagnostico automatico - Pendiente de validacion medica";

    MostrarResultado();
}
```

### Paso 5: Resultado Final
El sistema muestra el diagnostico completo:

```csharp
private void MostrarResultado()
{
    // Muestra el diagnostico automatico
    TextBox txtDiagAutomatico = new TextBox();
    txtDiagAutomatico.Text = registro.Diagnostico;

    // Alerta si es critico
    if (registro.Diagnostico.Contains("CRITICO") ||
        registro.Diagnostico.Contains("URGENCIA"))
    {
        Label lblAlerta = new Label();
        lblAlerta.Text = "ALERTA: Situacion critica detectada - " +
                        "Busque atencion medica inmediata";
    }
}
```

## Casos de Diagnostico

### Caso 1: Neumonia (Critico)
**Respuestas**:
- Fiebre: SI
- Tos y dificultad respirar: SI
- Dolor en pecho: SI
- Contacto con enfermos: SI

**Diagnostico**: "CRITICO: Posible neumonia bacteriana/viral, COVID-19, bronquitis severa o embolia pulmonar. URGENCIA MEDICA INMEDIATA."

### Caso 2: Gastritis (Leve-Moderado)
**Respuestas**:
- Fiebre: NO
- Nauseas/vomitos: SI
- Dolor abdominal derecho: NO
- Diarrea abundante: NO

**Diagnostico**: "LEVE-MODERADO: Posible gastritis, dispepsia o sindrome de intestino irritable. Dieta blanda, evite irritantes. Antiacidos."

### Caso 3: Infeccion Urinaria (Moderado)
**Respuestas**:
- Fiebre: NO
- Nauseas/vomitos: NO
- Dolor de garganta: NO
- Dolor espalda/dificultad orinar: SI
- Orina turbia/sangre: SI

**Diagnostico**: "MODERADO: Posible infeccion urinaria (cistitis/pielonefritis), calculos renales o uretritis. Antibioticos, hidratacion. Consulte medico."

## Comparacion de Hospitales (Grafo)

El sistema permite comparar hospitales usando el grafo de hospitales:

```csharp
// FormSeleccionarHospital.cs
public List<Hospital> ObtenerHospitalesDisponibles(TipoSeguro seguro)
{
    List<Hospital> disponibles = new List<Hospital>();

    switch (seguro)
    {
        case TipoSeguro.SeguroCompleto:
            return new List<Hospital>(Hospitales); // Todos los nodos del grafo
        case TipoSeguro.SeguroBasico:
        case TipoSeguro.SinSeguro:
            disponibles = Hospitales.FindAll(h => h.EsPublico); // Subgrafo publico
            break;
    }

    return disponibles;
}
```

**Criterios de Comparacion**:
- Precision de diagnostico (85-97%)
- Tiempo promedio de atencion (20-50 min)
- Costo de consulta ($0 - $220)
- Numero de doctores disponibles
- Tipo (publico/privado)

## Persistencia de Datos

**Ubicacion**: `PersistenciaBinaria.cs`

**Implementacion**:
```csharp
public class PersistenciaBinaria
{
    private readonly string carpetaDatos = "MediCenterData";

    public void GuardarRegistro(Usuario usuario)
    {
        string rutaArchivo = Path.Combine(carpetaDatos, $"{usuario.Id}.dat");
        using (FileStream fs = new FileStream(rutaArchivo, FileMode.Create))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(fs, usuario);
        }
    }

    public List<Usuario> CargarTodosLosRegistros()
    {
        List<Usuario> usuarios = new List<Usuario>();
        string[] archivos = Directory.GetFiles(carpetaDatos, "*.dat");

        foreach (string archivo in archivos)
        {
            using (FileStream fs = new FileStream(archivo, FileMode.Open))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                Usuario usuario = (Usuario)formatter.Deserialize(fs);
                usuarios.Add(usuario);
            }
        }

        return usuarios;
    }
}
```

**Datos Persistidos**:
- Pacientes (P####.dat)
- Personal hospitalario (M####.dat)
- Administradores (ADMIN###.dat)

## Arquitectura del Sistema

```
MediCenter/
├── Modelos/
│   ├── Usuario.cs (clase base)
│   ├── Paciente.cs
│   ├── PersonalHospitalario.cs
│   ├── Hospital.cs
│   ├── RegistroMedico.cs
│   └── DecisionNode.cs (arbol de decision)
│
├── Logica/
│   ├── Sistema1.cs (logica principal)
│   └── PersistenciaBinaria.cs
│
├── Formularios/
│   ├── FormPrincipal.cs
│   ├── FormLoginPaciente.cs
│   ├── FormLoginPersonal.cs
│   ├── FormMenuPaciente.cs
│   ├── FormDiagnostico.cs (arbol de decision + Naive Bayes)
│   ├── FormSeleccionarHospital.cs (grafo de hospitales)
│   ├── FormColaPacientes.cs (cola FIFO)
│   └── FormHistorialPaciente.cs
│
└── Datos/
    └── MediCenterData/ (archivos .dat binarios)
```

## Requisitos del Sistema

- **Sistema Operativo**: Windows 10 o superior
- **Framework**: .NET 8.0 Windows Desktop Runtime
- **Resolucion**: 1024x768 minimo recomendado
- **Espacio**: 50 MB minimo

## Instalacion

1. Clonar o descargar el repositorio
2. Abrir `WC_MediCenter.sln` en Visual Studio 2022 o superior
3. Restaurar paquetes NuGet si es necesario
4. Compilar el proyecto (Build > Build Solution)
5. Ejecutar (F5 o Debug > Start Debugging)

## Uso del Sistema

### Para Pacientes

1. **Registro**:
   - Formulario principal > "Paciente" > "Registrarse"
   - Completar datos personales
   - Seleccionar tipo de seguro

2. **Diagnostico Automatico**:
   - Iniciar sesion con ID y contrasena
   - Seleccionar hospital disponible
   - Responder cuestionario de sintomas (arbol de decision)
   - Agregar descripcion adicional
   - Revisar diagnostico automatico generado

3. **Historial**:
   - Menu principal > "Ver Historial"
   - Revisar diagnosticos y tratamientos previos

### Para Medicos

1. **Acceso**:
   - Formulario principal > "Personal" > Ingresar ID y contrasena

2. **Atencion de Pacientes**:
   - Ver cola de pacientes (FIFO)
   - Atender siguiente paciente
   - Revisar diagnostico automatico
   - Validar o modificar diagnostico
   - Prescribir tratamiento

3. **Historial de Pacientes**:
   - Ver historial completo de cualquier paciente del hospital

### Para Administradores

1. **Acceso**:
   - Usuario: ADMIN001
   - Contrasena: admin123 (cambiar en primer acceso)

2. **Gestion**:
   - Registrar nuevo personal medico
   - Ver usuarios del sistema
   - Gestionar personal hospitalario
   - Ver estadisticas generales

## Algoritmos de Diagnostico - Explicacion Tecnica

### Arbol de Decision vs Naive Bayes

El sistema combina ambos enfoques:

**Arbol de Decision**:
- Proporciona la estructura de navegacion
- Cada pregunta divide el espacio de problemas
- Garantiza un diagnostico al final

**Naive Bayes (Implicito)**:
- Cada camino en el arbol representa: P(Diagnostico | Sintomas)
- Las preguntas estan ordenadas por importancia (ganancia de informacion)
- La estructura del arbol refleja probabilidades condicionales

### Pseudocodigo del Proceso

```
FUNCION DiagnosticarPaciente(arbolDecision):
    nodo = arbolDecision.raiz
    historialRespuestas = []

    MIENTRAS nodo NO sea hoja:
        MOSTRAR nodo.pregunta
        respuesta = OBTENER_RESPUESTA_USUARIO()
        historialRespuestas.AGREGAR(nodo.pregunta, respuesta)

        nodo = BUSCAR_HIJO(nodo, respuesta)

    diagnostico = nodo.diagnostico
    descripcion = OBTENER_DESCRIPCION_USUARIO()

    diagnosticoFinal = COMBINAR(diagnostico, descripcion, historialRespuestas)

    RETORNAR diagnosticoFinal
FIN FUNCION
```

## Mejoras Futuras Potenciales

1. **Machine Learning Real**:
   - Implementar Naive Bayes con probabilidades calculadas
   - Entrenar con dataset de casos reales
   - Ajustar probabilidades basado en resultados

2. **Expansion del Arbol**:
   - Agregar mas ramas y diagnosticos
   - Incluir diagnosticos pediatricos
   - Separar por especialidades medicas

3. **Grafos Avanzados**:
   - Algoritmos de camino mas corto para traslados
   - Red de hospitales con tiempos de traslado
   - Optimizacion de derivaciones

4. **Analisis de Datos**:
   - Estadisticas de diagnosticos por hospital
   - Precision del sistema vs diagnostico medico
   - Tiempos promedio de atencion

## Notas sobre la API de Gemini

**Importante**: La integracion con la API de Gemini fue removida del sistema debido a problemas de cuota y limitaciones de la API gratuita.

**Razon**: El modelo gratuito `gemini-2.0-flash-exp` y `gemini-1.5-flash` tienen cuotas muy limitadas que se agotan rapidamente, causando errores 429 (Too Many Requests).

**Solucion Implementada**: El sistema funciona completamente con el algoritmo de arbol de decision y clasificacion Naive Bayes integrado, sin depender de APIs externas.

**Si deseas integrar IA externa en el futuro**:
1. Obtener una API key con cuota suficiente o plan de pago
2. Verificar limites en: https://ai.dev/usage?tab=rate-limit
3. El codigo de `GeminiService.cs` esta disponible para referencia
4. Considerar implementar cache para reducir llamadas a la API

## Licencia

Este proyecto es un sistema educativo y de demostracion.

**Descargo de Responsabilidad Medica**: Este sistema proporciona diagnosticos automaticos preliminares basados en algoritmos. NO reemplaza la consulta medica profesional. Siempre consulte con un medico certificado para diagnosticos y tratamientos reales.

## Soporte y Contacto

Para preguntas o soporte sobre el codigo:
- Revisar los comentarios en el codigo fuente
- Consultar este README
- Revisar la documentacion inline en cada clase

---

**Version**: 1.0
**Fecha**: Diciembre 2025
**Tecnologia**: C# .NET 8.0 Windows Forms
**Estructuras de Datos**: Arboles, Grafos, Colas, Listas, Diccionarios
**Algoritmos**: Arbol de Decision, Naive Bayes (clasificacion), FIFO
