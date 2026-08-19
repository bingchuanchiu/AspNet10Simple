using System;
using System.Collections.Generic;

namespace AspNet10Simple.Models;
public partial class EfUser
{
    public int EfUserId { get; set; }

    public int? UserTypeId { get; set; }

    public string? Username { get; set; }

    public string? Firstname { get; set; }

    public string? Lastname { get; set; }

    public string? Emplid { get; set; }

    public string? Email { get; set; }

    public bool? EmailNotifications { get; set; }

    public string? Thumbnail { get; set; }

    public bool? IsDisabled { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ICollection<EfConfirmatonCode> EfConfirmatonCodes { get; set; } = new List<EfConfirmatonCode>();

    public virtual ICollection<EfPassword> EfPasswords { get; set; } = new List<EfPassword>();

    public virtual ICollection<EfUserAssignedCellCarrier> EfUserAssignedCellCarriers { get; set; } = new List<EfUserAssignedCellCarrier>();

    public virtual ICollection<EfUserAssignedGroup> EfUserAssignedGroups { get; set; } = new List<EfUserAssignedGroup>();

    public virtual ICollection<EfUserAssignedRole> EfUserAssignedRoles { get; set; } = new List<EfUserAssignedRole>();
}
