using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BaltaDapper.Models;

[Table("[PostTag]")]
public class PostTag
{
    public int PostId { get; set; }
    public int TagId { get; set; }
}
