using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BaltaDapper.Models;

[Table("[UserRole]")]
public class UserRole
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
}
