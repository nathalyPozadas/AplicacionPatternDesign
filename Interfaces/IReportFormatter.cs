using Practico2.Models;

namespace Practico2.Interfaces
{
    public interface IReportFormatter
    {
        byte[] Format(Report report);
    }
}
