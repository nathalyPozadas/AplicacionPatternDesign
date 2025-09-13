using Practico2.Interfaces;
using Practico2.Models;

namespace Practico2.Decorators
{
    public class HeaderDecorator : ReportDecorator 
    {
        public HeaderDecorator(IReportFormatter formatter) : base(formatter) { }

        public override byte[] Format(Report report)
        {
            report.Content = "Encabezado\n" + report.Content;
            return _formatter.Format(report);
        }
    }
}
