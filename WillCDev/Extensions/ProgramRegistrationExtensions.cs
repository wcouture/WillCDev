using Microsoft.AspNetCore.Components;
using System.Reflection;
using WillCDev.Components;
using Shared.Attributes;
using Shared.Services;
using WillCDev.Services;
using Shared.Models;

namespace WillCDev.Extensions
{
    public static class ProgramRegistrationExtensions
    {
        private static void RegisterProgram(ref ProgramRegistry registry, ProgramAttribute attribute, Type type)
        {
            // We have a class marked as a program
            ShrinkWindowAttribute? shrinkWindow = type.GetCustomAttribute<ShrinkWindowAttribute>();
            CustomFrameSizeAttribute? customFrameSizeAttribute = type.GetCustomAttribute<CustomFrameSizeAttribute>();

            if (shrinkWindow != null)
            {
                // program marked with shrink window attribute, set the property to true
                attribute.SetShrinkWindowOnLoad(true);
            }
            else if (customFrameSizeAttribute != null)
            {
                // program marked with custom frame size attribute, set the properties accordingly
                attribute.SetWindowSize(customFrameSizeAttribute.Width, customFrameSizeAttribute.Height);
            }

            attribute.SetComponentType(type);
            registry.Register(attribute);
        }

        public static void RegisterProgramsFromAssembly(this IServiceCollection services, IConfiguration configuration)
        {
            var registry = new ProgramRegistry();
            var assembly = typeof(App).Assembly;

            foreach (var type in assembly.GetTypes().Where(t => typeof(IProgram).IsAssignableFrom(t)))
            {
                var attribute = type.GetCustomAttribute<ProgramAttribute>();
                if (attribute != null)
                {
                    RegisterProgram(ref registry, attribute, type);
                }
            }

            // Custom programs
            var programPath = configuration["DllPluginPath"];
            if (string.IsNullOrEmpty(programPath))
            {
                throw new DirectoryNotFoundException($"The program path '{programPath}' is invalid.");
            }

            if (!Directory.Exists(programPath))
            {
                Directory.CreateDirectory(programPath);
            } else
            {
                var files = Directory.GetFiles(programPath, "*.dll");
                foreach (var file in files)
                {
                    var programAssembly = Assembly.LoadFrom(file);
                    foreach (var type in programAssembly.GetTypes().Where(t => typeof(ComponentBase).IsAssignableFrom(t)))
                    {
                        var attribute = type.GetCustomAttribute<ProgramAttribute>();
                        if (attribute != null)
                        {
                            RegisterProgram(ref registry, attribute, type);
                        }
                    }
                }
            }

            services.AddSingleton<IProgramRegistry>(registry);
        }
    }
}
