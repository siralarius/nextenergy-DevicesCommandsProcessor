using DevicesCommandsProcessor.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevicesCommandsProcessor.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class KafkaMockController : ControllerBase
    {
        private readonly CommandsSender _commandsSender;
        public KafkaMockController(CommandsSender commandsSender)
        {
            _commandsSender = commandsSender;
        }

        [HttpPost(Name = "PostEventFromKafka")]
        public async Task<string> ProcessEvent(string signalFromkafka)
        {
            await _commandsSender.SendCommands(signalFromkafka);
            return "All devices processed";
        }
        [HttpGet]
        public string Get()
        {
            return "Kafka Mock is running";
        }
    }
}
