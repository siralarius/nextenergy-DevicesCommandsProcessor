using DevicesCommandsProcessor.Models;

namespace DevicesCommandsProcessor.Services
{
    public class CommandsSender
    {
        private IHttpClientFactory _httpClientFactory;
        private List<Device> devices = new List<Device>
        {
            new Device { Id = 1, Endpoint = "http://device1/api/command" },
            new Device { Id = 2, Endpoint = "http://device2/api/command" },
            // ... more devices
            // In real scenario, devices would be loaded from the database
        };

        public CommandsSender(IHttpClientFactory httpClientFactory) 
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task SendCommands( string signal)
        {
            var client = _httpClientFactory.CreateClient();

            var throttler = new SemaphoreSlim(100); // limit concurrency

            var tasks = devices.Select(async device =>
            {
                if (device.Status != "Online" || device.EndpointStatus == "Not Reachable")                  return;
                if (signal == "charge" && device.Charge == 100) return;
                if (signal == "discharge" && device.Charge == 0) return;

                await throttler.WaitAsync();

                try
                {
                    await client.PostAsJsonAsync( device.Endpoint, signal);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in Device: {device.Id}, {ex.Message}");
                }
                finally
                {
                    throttler.Release();
                }
            });

            await Task.WhenAll(tasks);
        }
    }

}
