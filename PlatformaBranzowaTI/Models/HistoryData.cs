using System.ComponentModel.DataAnnotations;

namespace PlatformaBranzowaTI.Models
{
    public class HistoryData
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
        public string Tags { get; set; }
    }
}
