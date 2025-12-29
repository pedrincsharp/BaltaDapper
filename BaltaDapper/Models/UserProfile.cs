using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BaltaDapper.Models;

[Table("UserProfile")]
public class UserProfile
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProfileId { get; set; }
    [Write(false)]
    public string NameProfile { get; set; } = string.Empty;
    [Write(false)]
    public string NameUser { get; set; } = string.Empty;
}

 