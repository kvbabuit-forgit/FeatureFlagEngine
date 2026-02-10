using FeatureFlag.Core.Entities;
using FeatureFlag.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FeatureFlag.Core.Services
{
    public class FeatureEvaluator
    {
        public bool IsEnabled(
            Feature feature,
            IEnumerable<FeatureOverride> overrides,
            EvaluationContext context)
        {
            // User override
            if (!string.IsNullOrEmpty(context.UserId))
            {
                var userOverride = overrides.FirstOrDefault(o =>
                    o.Type == OverrideType.User &&
                    o.TargetId == context.UserId);

                if (userOverride != null)
                    return userOverride.Enabled;
            }

            // Group override
            var groupOverride = overrides.FirstOrDefault(o =>
                o.Type == OverrideType.Group &&
                context.GroupIds.Contains(o.TargetId));

            if (groupOverride != null)
                return groupOverride.Enabled;

            // Global default
            return feature.DefaultEnabled;
        }
    }
}
