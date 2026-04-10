using Core;

namespace Training_Section.Models
{
    public class InteractiveDetailsViewModel
    {
        public Training Training { get; set; }
        public IEnumerable<Interactive_Details> Details { get; set; }
        public int CurrentStep { get; set; }
        public Interactive_Details CurrentDetail { get; set; } // Новое свойство
        public IEnumerable<Parameters> Parameters { get; set; } // Новый массив параметров
    }

}




