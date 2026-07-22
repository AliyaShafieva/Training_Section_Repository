using Core;

namespace Training_Section.Models
{
    public class InteractiveDetailsViewModel
    {
        public Training Training { get; set; }
        public IEnumerable<StepTraining> Details { get; set; }
        public int CurrentStep { get; set; }
        public StepTraining CurrentStepDetail { get; set; }
        public InteractiveDetails InteractiveDetails { get; set; }
        public Image CurrentImage { get; set; }
        public IEnumerable<Parameters> Parameters { get; set; }
        public string CurrentResolution { get; set; }
        public IEnumerable<Image> AllAvailableImages { get; set; }
    }

}



