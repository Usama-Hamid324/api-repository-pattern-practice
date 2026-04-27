using System;
using System.Collections.Generic;

namespace MyFirstApi.Models;

public partial class User
{
    public int Id { get; set; }

    public string UserName { get; set; }

    public string Address { get; set; } = null!;

    public int Age { get; set; }
    public string Role { get; set; }
    public string PasswordHash { get; set; }
}
