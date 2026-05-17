using System.ComponentModel.DataAnnotations.Schema;

namespace Core
{
    public class Training
    {
        public int ID { get; set; }
        public string TrainingName { get; set; }
        [NotMapped] // Чтобы EF не искал это поле в БД
        public string? FirstStepImageUrl { get; set; }
    }
}
