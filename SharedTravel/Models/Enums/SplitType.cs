using System.ComponentModel;

namespace SharedTravel.Models;

public enum SplitType
{
    [Description("Equally")] Equally,      // Поровну между всеми
    [Description("By selected")] BySelected,   // Поровну между выбранными людьми
    [Description("By amount")] ByAmount      // Конкретные суммы
}