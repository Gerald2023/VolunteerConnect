using System;
using System.Collections.Generic;

namespace AgileTeam3.VolunteerConnect.PL;

public partial class tblUser_Profile
{
    public int Id { get; set; }

    public int? UserTypeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? ImagePath { get; set; }
}
