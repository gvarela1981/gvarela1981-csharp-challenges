public static class LogAnalysis 
{
    // Valid logLine must include all formats not just the pattern
    // "[<LEVEL>]: <MESSAGE>" specified in the instructions.
    // Test cases validates logLine with non-matching patterns

    // Validate log format
    private static (string level, string message) ValidateLogFormatAndSplit(string logLine)
        {
            // Validate test cases where logFormat is required
            if (logLine is null)
                throw new ArgumentNullException(nameof(logLine));
    
            // Split ": " in 2 => [0] level , [1] message
            var parts = logLine.Split(new[] { ": " }, 2, StringSplitOptions.None);
            if (parts.Length != 2)
                throw new FormatException("Formato inválido: se esperaba separador ': '.");

            if (parts.Length < 2)
                throw new FormatException("Formato inválido: longitud insuficiente en el encabezado.");

            if (!(parts[0][0] == '[' || parts[0][^1] == ']'))
                throw new FormatException("Formato inválido: <LEVEL> debe iniciar con '[' y terminar con ']'.");

            return (parts[0], parts[1]);
        }
    
    // TODO: define the 'SubstringAfter()' extension method on the `string` type
    public static string SubstringAfter(this string logLine, string strPattern)
        {
            // Return text after the first occurance of the strPattern in parameter
            // if parameter is longer than 1 char extract all chars in strPattern
            if (logLine is null) throw new ArgumentNullException(nameof(logLine));
            if (strPattern is null) throw new ArgumentNullException(nameof(strPattern));
            try {
                var response = logLine.Substring(logLine.IndexOf(strPattern) + strPattern.Length);
                return response;
            }            
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error al extraer substring después del patrón '{strPattern}'.", ex);
            }
        }

    // TODO: define the 'SubstringBetween()' extension method on the `string` type
    public static string SubstringBetween(this string logLine, string startPattern, string endPattern)
        {
            // Return all characters between startPattern and endPattern
            if (logLine is null) throw new ArgumentNullException(nameof(logLine));
            if (startPattern is null) throw new ArgumentNullException(nameof(startPattern));
            if (endPattern is null) throw new ArgumentNullException(nameof(endPattern));

            try {
                // 1) Find start index 
                int startIndex = logLine.IndexOf(startPattern, StringComparison.Ordinal);
                if (startIndex < 0)
                    throw new FormatException($"No se encontró startPattern '{startPattern}'.");
                // exclude startPattern from result
                startIndex += startPattern.Length;
        
                // 2) Find endPattern excluding string at the left of startIndex
                int endIndex = logLine.IndexOf(endPattern, startIndex, StringComparison.Ordinal);
                if (endIndex < 0)
                    throw new FormatException($"No se encontró endPattern '{endPattern}' después de startPattern.");
        
                // 3) Find lenght of substring for string extraction
                int length = endIndex - startIndex;
                if (length < 0)
                    throw new FormatException("Los patrones están desordenados o solapados.");
        
                return logLine.Substring(startIndex, length);

            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Error al extraer substring entre patrones '{startPattern}' y '{endPattern}'.", ex);
            }
        }
   
    // TODO: define the 'Message()' extension method on the `string` type
    public static string Message(this string logLine)
        {
            // Validate log Format and return <MESSAGE> part of the string
            if (logLine is null) throw new ArgumentNullException(nameof(logLine));
            return ValidateLogFormatAndSplit(logLine).message;
        }

    // TODO: define the 'LogLevel()' extension method on the `string` type
    public static string LogLevel(this string logLine)
        {
            // Validate log Format and return <LEVEL> part of the string
            if (logLine is null) throw new ArgumentNullException(nameof(logLine));
            var parsed = ValidateLogFormatAndSplit(logLine);
            return parsed.level[1..^1];
        }
}