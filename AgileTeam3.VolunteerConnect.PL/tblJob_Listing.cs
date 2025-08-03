using System;
using System.Collections.Generic;

namespace AgileTeam3.VolunteerConnect.PL;

public partial class tblJob_Listing
{
    public int Id { get; set; }

    public int nonProfitId { get; set; }

    public string Title { get; set; } = null!;

    public DateOnly Date { get; set; }

    public string Location { get; set; } = null!;

    public string Description { get; set; } = null!;
}
