using FitnessAppIntership.Data.Entities;

namespace FitnessAppIntership.Models
{
    public class RepairViewModel
    {
        public Guid EquipmentId { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
    }
}
