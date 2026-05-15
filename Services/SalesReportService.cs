using System.Globalization;
using System.Text;

namespace ContosoPizza.Services;

public static class SalesReportService
{
    public static void GenerateSalesSummaryReport(string inputDirectory, string outputFilePath)
    {
        if (inputDirectory is null) throw new ArgumentNullException(nameof(inputDirectory));
        if (outputFilePath is null) throw new ArgumentNullException(nameof(outputFilePath));
        if (!Directory.Exists(inputDirectory)) throw new DirectoryNotFoundException(inputDirectory);

        var sb = new StringBuilder();
        var totalSales = 0m;
        var fileDetails = new List<(string FileName, decimal Amount)>();

        var files = Directory.GetFiles(inputDirectory);
        foreach (var file in files)
        {
            var fileTotal = 0m;
            try
            {
                var lines = File.ReadAllLines(file);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var cleaned = line.Trim()
                                     .Replace("$", string.Empty)
                                     .Replace("€", string.Empty)
                                     .Replace("£", string.Empty)
                                     .Replace(",", string.Empty)
                                     .Replace("(", "-")
                                     .Replace(")", string.Empty);

                    if (decimal.TryParse(cleaned, NumberStyles.Number | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
                        fileTotal += value;
                }
            }
            catch
            {
                continue;
            }

            fileDetails.Add((Path.GetFileName(file), fileTotal));
            totalSales += fileTotal;
        }

        sb.AppendLine("Sales Summary");
        sb.AppendLine("----------------------------");
        sb.AppendLine();
        sb.AppendLine($" Total Sales: {totalSales.ToString("C", CultureInfo.CurrentCulture)}");
        sb.AppendLine();
        sb.AppendLine(" Details:");
        foreach (var d in fileDetails)
            sb.AppendLine($"  {d.FileName}: {d.Amount.ToString("C", CultureInfo.CurrentCulture)}");

        var outDir = Path.GetDirectoryName(outputFilePath);
        if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
            Directory.CreateDirectory(outDir);

        File.WriteAllText(outputFilePath, sb.ToString());
    }
}
