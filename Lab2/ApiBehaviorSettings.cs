namespace Lab2
{
    public class ApiBehaviorSettings
    {
        public bool EnableCaching { get; set; }
        public bool IncludeDebugInfo { get; set; }
        public float MaxArrowThickness { get; set; }
        public List<string> ForbiddenFigureShapes { get; set; } = new();
        public bool AllowDeleteAll { get; set; }
    }

}
