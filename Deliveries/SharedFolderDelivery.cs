using Practico2.Interfaces;

namespace Practico2.Deliveries
{
    public class SharedFolderDelivery : IReportDelivery
    {
        public void Deliver(byte[] reportContent)
        {
            Console.WriteLine("Guardado en carpeta compartida: " + System.Text.Encoding.UTF8.GetString(reportContent));
        }
    }
}
