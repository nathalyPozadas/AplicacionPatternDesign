using Practico2.Interfaces;
using Practico2.Models;

namespace Practico2.Formatters
{
    public class ExcelFormatter : IReportFormatter
    {
        public byte[] Format(Report report)
        {
            return System.Text.Encoding.UTF8.GetBytes("Excel: " + report.Content);
        }
    }
}
