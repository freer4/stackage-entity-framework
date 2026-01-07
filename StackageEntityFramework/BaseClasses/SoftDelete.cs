using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace StackageEntityFramework.BaseClasses;

public interface ISoftDelete : ISoftDelete<int> { }
public interface ISoftDelete<TKey>
    where TKey: IEquatable<TKey>
{
    public bool? Deleted { get; set; }
    public DateTime? DeletedDateTime { get; set; }
}