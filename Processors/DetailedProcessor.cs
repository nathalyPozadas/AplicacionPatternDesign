using Practico2.Interfaces;
using Practico2.Models;

namespace Practico2.Processors
{
    public class DetailedProcessor : IReportProcessor
    {
        public void Process(Report report)
        {
            report.Content += "\nProcesamiento Detallado Aplicado";
        }
    }
}
