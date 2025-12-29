using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BaltaDapper.Models;

[Table("[User]")]
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    [Write(false)]
    public List<Role> Roles { get; set; }
    [Write(false)]
    public List<Profile> Profiles { get; set; }

    public User()
    {
        Roles = new List<Role>();
        Profiles = new List<Profile>();
    }
}
