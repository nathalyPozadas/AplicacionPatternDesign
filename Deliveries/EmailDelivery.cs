using Practico2.Interfaces;

namespace Practico2.Deliveries
{
    public class EmailDelivery : IReportDelivery
    {
        public void Deliver(byte[] reportContent)
        {
            Console.WriteLine("Envio por Email: " + System.Text.Encoding.UTF8.GetString(reportContent));
        }
    }
}
