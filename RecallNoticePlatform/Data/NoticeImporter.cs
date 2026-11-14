using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using RecallNoticePlatform.Models;

namespace RecallNoticePlatform.Data
{
    // Loads the FDA recall notices from the provided spreadsheet into the database.
    public static class NoticeImporter
    {
        private const string FileName = "FDAdataset.xlsx";

        public static async Task ImportAsync(ApplicationDbContext context)
        {
            // Only import once, when the table is empty
            if (await context.Notices.AnyAsync())
            {
                return;
            }

            var path = Path.Combine(AppContext.BaseDirectory, "Data", FileName);
            if (!File.Exists(path))
            {
                return;
            }

            using var workbook = new XLWorkbook(path);
            var sheet = workbook.Worksheet(1);
            var notices = new List<Notice>();

            // Row 1 holds the column headings
            foreach (var row in sheet.RowsUsed().Skip(1))
            {
                var recallNumber = Clean(row.Cell(4).GetString());

                // Skip the blank rows found in the spreadsheet
                if (string.IsNullOrEmpty(recallNumber))
                {
                    continue;
                }

                notices.Add(new Notice
                {
                    ProductCode = Clean(row.Cell(1).GetString()),
                    ProductCodeName = Clean(row.Cell(2).GetString()),
                    RegulationNumber = NullIfEmpty(row.Cell(3).GetString()),
                    RecallNumber = recallNumber,
                    ProductDescription = Clean(row.Cell(5).GetString()),
                    TradeName = NullIfEmpty(row.Cell(6).GetString()),
                    RecallClass = int.TryParse(Clean(row.Cell(7).GetString()), out var recallClass) ? recallClass : 0,
                    ClassificationDate = ReadDate(row.Cell(8)),
                    PostedDate = ReadDate(row.Cell(9)),
                    TerminationDate = ReadDate(row.Cell(10)),
                    FeiNumber = NullIfEmpty(row.Cell(11).GetString()),
                    FirmName = Clean(row.Cell(12).GetString()),
                    RecallReason = Clean(row.Cell(13).GetString())
                });
            }

            context.Notices.AddRange(notices);
            await context.SaveChangesAsync();
        }

        // Removes extra spaces and line breaks from text
        private static string Clean(string value)
        {
            return string.Join(" ", value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }

        private static string? NullIfEmpty(string value)
        {
            var cleaned = Clean(value);
            return cleaned.Length == 0 ? null : cleaned;
        }

        // Dates appear as real date cells or as text such as 12/02/2015
        private static DateTime? ReadDate(IXLCell cell)
        {
            if (cell.IsEmpty())
            {
                return null;
            }

            if (cell.DataType == XLDataType.DateTime)
            {
                return cell.GetDateTime();
            }

            var text = Clean(cell.GetString());
            if (DateTime.TryParse(text, System.Globalization.CultureInfo.GetCultureInfo("en-US"), out var date))
            {
                return date;
            }

            return null;
        }
    }
}
