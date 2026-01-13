using Microsoft.EntityFrameworkCore;
using PlatformaBranzowaTI.Models;

namespace PlatformaBranzowaTI.DAL
{
    public class HistoryContext : DbContext
    {
        public DbSet<HistoryData> HistoryDatas { get; set; }

        public HistoryContext(DbContextOptions<HistoryContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HistoryData>().HasData(
                new HistoryData
                {
                    Id = 1,
                    Title = "Pole \"A\" - 01-10-2025",
                    Date = new DateTime(2025, 10, 1),
                    ImageUrl = "https://cdn.pixabay.com/photo/2015/08/23/14/19/cornfield-902877_960_720.jpg",
                    Description = "Stan pola: dojrzewająca kukurydza, częściowo zniszczona roślinność po ostatniej burzy, wymaga podlewania.",
                    Tags = "#kukurydza #wilgotność #burza"
                },
                new HistoryData
                {
                    Id = 2,
                    Title = "Pole \"A\" - 02-10-2025",
                    Date = new DateTime(2025, 10, 2),
                    ImageUrl = "https://cdn.pixabay.com/photo/2015/08/23/14/19/cornfield-902877_960_720.jpg",
                    Description = "Stan pola: dojrzewająca kukurydza, brak nowych uszkodzeń.",
                    Tags = "#kukurydza #słońce"
                },
                new HistoryData
                {
                    Id = 3,
                    Title = "Pole \"B\" - 05-10-2025",
                    Date = new DateTime(2025, 10, 5),
                    ImageUrl = "https://cdn.pixabay.com/photo/2015/08/23/14/19/cornfield-902877_960_720.jpg",
                    Description = "Stan pola: zbiory rozpoczęte.",
                    Tags = "#kukurydza #zbiory"
                },
                new HistoryData
                {
                    Id = 4,
                    Title = "Pole \"A\" - 12-10-2025",
                    Date = new DateTime(2025, 10, 12),
                    ImageUrl = "https://cdn.pixabay.com/photo/2015/08/23/14/19/cornfield-902877_960_720.jpg",
                    Description = "Stan pola: zakończenie sezonu.",
                    Tags = "#kukurydza #jesień"
                }
            );
        }
    }
}
