using Practico2.Formatters;
using Practico2.Interfaces;

namespace Practico2.Factories
{
    public static class ReportFactory
    {
        public static IReportFormatter GetFormatter(string type)
        {
            return type.ToLower() switch
            {
                "pdf" => new PDFFormatter(),
                "excel" => new ExcelFormatter(),
                "csv" => new CSVFormatter(),
                _ => throw new ArgumentException("Formato no soportado")
            };
        }
    }

}
