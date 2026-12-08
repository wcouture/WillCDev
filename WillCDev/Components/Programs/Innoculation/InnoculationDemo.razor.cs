using Microsoft.AspNetCore.Components;
using Shared.Attributes;
using Shared.Models;

namespace WillCDev.Components.Programs.Innoculation
{
    [ShrinkWindow]
    [Program("Innoculation", "Protect the patient from waves of diseases.", "Alert")]
    partial class InnoculationDemo : IProgram
    {
        [Parameter]
        public int AppId { get; set; }
        [Parameter]
        public int WindowId { get; set; }
    }
}
