using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfSetting
{
    public int EfSettingId { get; set; }

    public string? SettingName { get; set; }

    public string? DisplayName { get; set; }

    public string? Value { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }
}
