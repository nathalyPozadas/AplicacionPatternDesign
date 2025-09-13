using Practico2.Interfaces;
using Practico2.Models;

namespace Practico2.Processors
{
    public class EncryptedProcessor : IReportProcessor
    {
        public void Process(Report report)
        {
            report.Content += "\nContenido Encriptado";
        }
    }
}
