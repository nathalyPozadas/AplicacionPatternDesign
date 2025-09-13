using Practico2.Interfaces;

namespace Practico2.Deliveries
{
    public class APIDelivery : IReportDelivery
    {
        public void Deliver(byte[] reportContent)
        {
            Console.WriteLine("Envio por API: " + System.Text.Encoding.UTF8.GetString(reportContent));
        }
    }
}
