namespace HomeTuitionConnect.Models.ViewModels
{
    public class LandingPageViewModel
    {
        public int TotalTutors { get; set; }
        public int OpenQueries { get; set; }
        public int TotalParents { get; set; }
        public int TotalApplications { get; set; }
        public List<TuitionQuery> FeaturedQueries { get; set; } = new();
    }
}
