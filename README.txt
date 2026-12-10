MONITOREOTINACOSTM32 - SOLUCIÓN WINDOWS FORMS .NET 10

CONTENIDO
- MonitoreoTinacoSTM32.sln: solución para Visual Studio 2026.
- MonitoreoTinacoSTM32/MonitoreoTinacoSTM32.csproj: proyecto net10.0-windows y paquete System.IO.Ports 10.0.0.
- MonitoreoTinacoSTM32/Program.cs: punto de entrada.
- MonitoreoTinacoSTM32/Form1.cs: comunicación serial, procesamiento, gráficas GDI+ e historial.
- MonitoreoTinacoSTM32/Form1.Designer.cs: controles y distribución visual editable desde el Diseñador de Windows Forms.

INICIO
1. Extrae la carpeta del ZIP.
2. Abre MonitoreoTinacoSTM32.sln en Visual Studio 2026.
3. Permite la restauración de paquetes NuGet.
4. Ejecuta con F5.
5. Conecta la STM32F411CE por USB, selecciona el puerto COM y pulsa Conectar.

PROTOCOLO SERIAL ESPERADO
9600 baudios, 8 bits, sin paridad, 1 bit de parada.
DTR = true, RTS = true, salto de línea = LF (\n).
Cada línea debe contener exactamente cuatro campos separados por comas:
NIVEL,TEMPERATURA,ESTADO_AGUA,ESTADO_BOMBA
Ejemplos:
75,24.5,LIMPIA,OFF
60,25.0,SUCIA,ON

NOTAS
- Las lecturas se aceptan únicamente cuando llega una línea completa terminada en LF.
- Los decimales se interpretan con CultureInfo.InvariantCulture; utiliza punto decimal en el firmware.
- La gráfica conserva las últimas 50 muestras y la tabla muestra como máximo 100 filas.
- La exportación CSV incluye todas las lecturas recibidas durante la sesión actual, no solo las filas visibles.
- La aplicación puede abrirse sin la STM32; los valores en vivo aparecerán al establecer la conexión y recibir tramas válidas.
