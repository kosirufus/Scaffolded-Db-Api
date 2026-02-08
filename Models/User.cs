using System;
using System.Collections.Generic;

namespace ScaffoldedDbApi.Models;

public partial class User
{
    public string Id { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string? Password { get; set; }

    public string? Role { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Firstname { get; set; }

    public string? Lastname { get; set; }

    public int? AccessFailedCount { get; set; }

    public string? ConcurrencyStamp { get; set; }

    public bool? EmailConfirmed { get; set; }

    public bool? LockoutEnabled { get; set; }

    public DateTime? LockoutEnd { get; set; }

    public string? NormalizedEmail { get; set; }

    public string? NormalizedUserName { get; set; }

    public string? PasswordHash { get; set; }

    public string? PhoneNumber { get; set; }

    public bool? PhoneNumberConfirmed { get; set; }

    public string? SecurityStamp { get; set; }

    public bool? TwoFactorEnabled { get; set; }
}
