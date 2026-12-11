namespace Interviewer;

public static class ConsoleStyle
{
	private const string Bold = "\u001b[1m";
	private const string Dim = "\u001b[2m";
	private const string NormalIntensity = "\u001b[22m";

	public static void WriteBold(string text, ConsoleColor? color = null)
	{
		WriteLine(text, Bold, color);
	}

	public static void WriteDim(string text)
	{
		WriteLine(text, Dim, null);
	}

	private static void WriteLine(string text, string style, ConsoleColor? color)
	{
		if (color is not null)
			Console.ForegroundColor = color.Value;
		Console.WriteLine(Console.IsOutputRedirected ? text : $"{style}{text}{NormalIntensity}");
		Console.ResetColor();
	}
}
