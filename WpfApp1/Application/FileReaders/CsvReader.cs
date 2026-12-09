using Microsoft.VisualBasic.FileIO;

namespace WpfApp1.Application.FileReaders
{
    public class CsvReader
    {
        public CsvProductRow[] ReadRows(string path)
        {
            using var parser = new TextFieldParser(path);
            parser.SetDelimiters(",");
            parser.ReadFields();

            var rows = new List<CsvProductRow>();
            while (!parser.EndOfData)
            {
                var lineNumber = parser.LineNumber;
                var fields = parser.ReadFields();
                if (fields is null || fields.Length != 3)
                {
                    throw new FormatException($"Ожидались три поля в строке CSV {lineNumber}.");
                }

                rows.Add(new CsvProductRow(fields[0], fields[1], fields[2], lineNumber));
            }

            return rows.ToArray();
        }
    }

    public record CsvProductRow(string Name, string Price, string Count, long LineNumber);
}
