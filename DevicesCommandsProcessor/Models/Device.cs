namespace DevicesCommandsProcessor.Models
{
    public class Device
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Endpoint { get; set; }
        public string EndpointStatus { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public string FirmwareVersion { get; set; }
        public string Manufacturer { get; set; }
        public string SerialNumber { get; set; }
        public decimal Charge { get; set; }
        public string Status { get; set; }
    }
}
