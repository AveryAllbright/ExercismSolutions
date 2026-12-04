static class LogLine
{
    public static string Message(string logLine) {
        return logLine.Substring(logLine.IndexOf(":") + 1).Trim();
    }

    public static string LogLevel(string logLine)
    {
        if (logLine.Contains("ERROR")) return "error";
        if (logLine.Contains("INFO")) return "info";
        if(logLine.Contains("WARNING")) return "warning";
        return "whoops";
    }

    public static string Reformat(string logLine)
    {
       return Message(logLine) + $" ({LogLevel(logLine)})";
    }
}
