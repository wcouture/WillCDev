namespace Shared.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class ProgramAttribute : Attribute
    {
        private static int ProgramCount { get; set; } = 1000;
        public int ID { get; private set; } = 0;

        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public string IconName { get; private set; } = string.Empty;
        public bool DefaultTaskbarIcon { get; private set; } = true;
        public bool DefaultDesktopShortcut { get; private set; } = false;
        public bool ShrinkWindowOnLoad { get; private set; } = false;
        public int WindowWidth { get; private set; } = -1;
        public int WindowHeight { get; private set; } = -1;
        public Type ComponentType { get; private set; } = typeof(object);

        public ProgramAttribute(string programName, 
                                string programDescription = "New Program", 
                                string iconName = "Generic Document", 
                                bool defaultTaskbarIcon = true, 
                                bool defaultDesktopShortcut = false)
        {
            ID = ProgramAttribute.ProgramCount + 1;
            ProgramAttribute.ProgramCount++;

            Name = programName;
            Description = programDescription;
            IconName = iconName;
            DefaultDesktopShortcut = defaultDesktopShortcut;
            DefaultTaskbarIcon = defaultTaskbarIcon;
        }

        public void SetWindowSize(int width, int height)
        {
            WindowWidth = width;
            WindowHeight = height;
        }

        public void SetShrinkWindowOnLoad(bool shrinkWindow)
        {
            ShrinkWindowOnLoad = shrinkWindow;
        }

        public void SetComponentType(Type componentType)
        {
            ComponentType = componentType;
        }
    }
}
