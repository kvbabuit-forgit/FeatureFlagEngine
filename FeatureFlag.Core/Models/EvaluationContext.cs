using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FeatureFlag.Core.Models
{
    public class EvaluationContext
    {
        public string? UserId { get; set; }
        public List<string> GroupIds { get; set; } = new();
    }
}
