using Core;

namespace Training_Section.Models
{
    public class InteractiveDetailsViewModel
    {
        public Training Training { get; set; }
        public IEnumerable<StepTraining> Details { get; set; }
        public int CurrentStep { get; set; }
        // Это объект самого шага для навигации
        public StepTraining CurrentStepDetail { get; set; }
        // Это объект настроек (картинка, затемнение)
        public InteractiveDetails InteractiveDetails { get; set; }
        public Image CurrentImage { get; set; }
        public IEnumerable<Parameters> Parameters { get; set; }
        public string CurrentResolution { get; set; }
        public IEnumerable<Image> AllAvailableImages { get; set; }

        //public Training Training { get; set; }
        //public IEnumerable<StepTraining> Details { get; set; }
        //public int CurrentStep { get; set; }
        //public StepTraining CurrentDetail { get; set; }
        //public IEnumerable<Parameters> Parameters { get; set; } // Новый массив параметров
        //public string CurrentImageName { get; set; } // Имя текущего изображения
    }

}




