using Practico2.Interfaces;
using Practico2.Models;

namespace Practico2.Processors
{
    public class BasicProcessor : IReportProcessor
    {
        public void Process(Report report)
        {
            report.Content += "\nProcesamiento Básico Aplicado";
        }
    }
}
