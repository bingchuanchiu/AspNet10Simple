using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;

public partial class EfGroup
{
    public int EfGroupId { get; set; }

    public int EfGroupTypeId { get; set; }

    public string? GroupName { get; set; }

    public string? DisplayName { get; set; }

    public string? Description { get; set; }

    public bool? EmailNotifications { get; set; }

    public bool? SmsNotifications { get; set; }

    public bool? Enabled { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<EfGroupAssignedRole> EfGroupAssignedRoles { get; set; } = new List<EfGroupAssignedRole>();

    public virtual EfGroupType EfGroupType { get; set; } = null!;

    public virtual ICollection<EfUserAssignedGroup> EfUserAssignedGroups { get; set; } = new List<EfUserAssignedGroup>();
}
