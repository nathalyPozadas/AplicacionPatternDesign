using Practico2.Interfaces;
using Practico2.Models;

namespace Practico2.Decorators
{
    public abstract class ReportDecorator : IReportFormatter
    {
        protected IReportFormatter _formatter;
        public ReportDecorator(IReportFormatter formatter)
        {
            _formatter = formatter;
        }
        public abstract byte[] Format(Report report);
    }
}
