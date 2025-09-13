using Practico2.Interfaces;
using Practico2.Models;

namespace Practico2.Services
{
    public class ReportService
    {
        private readonly IReportProcessor _processor;
        private readonly IReportFormatter _formatter;
        private readonly IReportDelivery _delivery;

        public ReportService(IReportProcessor processor, IReportFormatter formatter, IReportDelivery delivery)
        {
            _processor = processor;
            _formatter = formatter;
            _delivery = delivery;
        }

        public void GenerateAndSendReport(Report report)
        {
            _processor.Process(report);

            byte[] formatted = _formatter.Format(report);

            _delivery.Deliver(formatted);
        }
    }

}
