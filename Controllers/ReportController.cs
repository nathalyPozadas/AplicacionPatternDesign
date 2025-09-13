using Microsoft.AspNetCore.Mvc;
using Practico2.Decorators;
using Practico2.Deliveries;
using Practico2.Factories;
using Practico2.Interfaces;
using Practico2.Models;
using Practico2.Processors;
using Practico2.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Practico2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        [HttpGet("generate")]
        public IActionResult Generate(string processorType, string formatType, string deliveryType)
        {
            var report = new Report { Title = "Reporte Financiero", Content = "Datos Agregados" };

            IReportProcessor processor = processorType.ToLower() switch
            {
                "basic" => new BasicProcessor(),
                "detailed" => new DetailedProcessor(),
                "encrypted" => new EncryptedProcessor(),
                _ => new BasicProcessor()
            };

            IReportFormatter formatter = ReportFactory.GetFormatter(formatType);

            formatter = new WatermarkDecorator(formatter);
            formatter = new HeaderDecorator(formatter);

            IReportDelivery delivery = deliveryType.ToLower() switch
            {
                "email" => new EmailDelivery(),
                "folder" => new SharedFolderDelivery(),
                "api" => new APIDelivery(),
                _ => new EmailDelivery()
            };

            var service = new ReportService(processor, formatter, delivery);
            service.GenerateAndSendReport(report);

            return Ok("Reporte generado y enviado");
        }
    }
}
