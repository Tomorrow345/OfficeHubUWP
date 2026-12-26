using System.Diagnostics;

string? argument = args
    .Select(arg => arg.Trim().Trim('"').TrimStart('/', '-'))
    .FirstOrDefault(arg =>
        arg.Equals("Word", StringComparison.OrdinalIgnoreCase) ||
        arg.Equals("Excel", StringComparison.OrdinalIgnoreCase) ||
        arg.Equals("PowerPoint", StringComparison.OrdinalIgnoreCase));

string? executable = argument?.ToLowerInvariant() switch
{
    "word" => "winword.exe",
    "excel" => "excel.exe",
    "powerpoint" => "powerpnt.exe",
    _ => null
};

if (executable is null)
{
    throw new ArgumentException(
        $"未提供有效的 Office 应用参数；实际收到：[{string.Join(", ", args)}]");
}

Process.Start(new ProcessStartInfo
{
    FileName = executable,
    UseShellExecute = true
});