static class LogLine

{

	// log structure: "[<LEVEL>]: <MESSAGE>"
	// example: "[ERROR]: Invalid operation"

    private static (string level, string message) SplitOnce(string logLine)
    {
        /// Split string on "]:", normalize and validate log format.
        /// Returns: (level, message)
        /// - level   = Left side of logLine with no [] transformed into lowecaps ("error")
        /// - message = Rigth side of logLine (raw message after ]:)
        if (logLine is null)
            throw new ArgumentNullException(nameof(logLine));

        var parts = logLine.Split(new[] { "]:" }, 2, StringSplitOptions.None);
        if (parts.Length != 2)
            throw new FormatException("Formato de log invalido");

        var level   = parts[0].Replace("[", "").Trim().ToLowerInvariant();  // p.ej., "ERROR"
        var message = parts[1].Trim();  // p.ej., " Invalid operation"
        
        // validate allowed levels
        if (level is not ("info" or "warning" or "error"))
            throw new FormatException("Formato de log invalido");

        return (level, message);
    }

    public static string Message(string logLine)
    {
        // get the <MESSAGE> portion of the log
        // example out => "Disk almost full"
        try {
            var (_, message) = SplitOnce(logLine);
            return message.Trim();          
        }
        catch {
            throw new NotImplementedException("Please implement the (static) LogLine.Message() method");
        }
    }

    public static string LogLevel(string logLine) 
    {
        // get the <LEVEL> portion of the log
        // example out => "error"
        try {
            var (level, _) = SplitOnce(logLine);
            return level;          
        }
        catch {
            throw new NotImplementedException("Please implement the (static) LogLine.LogLevel() method");
        }
    }

    public static string Reformat(string logLine)
    {
        // Return <MESSAGE> (<LEVEL>)
        // example out => "Operation completed (info)"       
        try {
            var (level, message) = SplitOnce(logLine);
            return $"{message} ({level})";          
        }
        catch {
            throw new NotImplementedException("Please implement the (static) LogLine.Reformat() method");
        }
    }
}
