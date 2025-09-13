using Practico2.Interfaces;
using Practico2.Models;

namespace Practico2.Decorators
{
    public class WatermarkDecorator : ReportDecorator
    {
        public WatermarkDecorator(IReportFormatter formatter) : base(formatter) { }

        public override byte[] Format(Report report)
        {
            report.Content += "\nMarca de Agua Agregada";
            return _formatter.Format(report);
        }
    }
}
