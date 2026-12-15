using System;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Cliver
{
    public static class JsonRoutines
    {
        /// <summary>
        /// Filters out fields from the last JObject in orderedByScope whose values match
        /// the effective values inherited from the preceding scope values.
        /// </summary>
        /// <param name="scopeValues">(!)must be ordered from leaf to root. They can be a mix of JObjects and strongly-typed objects.</param>
        public static JObject GetSingularity(params object[] scopeValues)
        {
            return GetSingularity(scopeValues.Select(a => a is JObject j ? j : JObject.FromObject(a)).ToArray());
        }

        /// <summary>
        /// Filters out fields from the last JObject in orderedByScope whose values match
        /// the effective values inherited from the preceding scope JObjects.
        /// </summary>
        /// <param name="scopeValues">(!)must be ordered from leaf to root</param>
        public static JObject GetSingularity(params JObject[] scopeValues)
        {
            if (scopeValues == null || scopeValues.Length == 0)
                return new JObject();
            // Clone the target (first) scope so we don't mutate the caller's instance
            var target = (JObject)scopeValues[0].DeepClone();
            // If there are no preceding scopes, everything in target is unique
            if (scopeValues.Length == 1)
                return target;
            // Build the combined effective baseline from all preceding scopes (0 .. Length - 2)
            var effectiveBaseline = new JObject();
            for (int i = scopeValues.Length - 1; i > 0; i--)
            {
                if (scopeValues[i] != null)
                    effectiveBaseline.Merge(scopeValues[i], DefaultMergeSettings);
            }
            pruneMatchingProperties(target, effectiveBaseline);
            return target;
        }

        /// <summary>
        /// Updates a strongly-typed object T by layering all JObjects
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="object"></param>
        /// <param name="scopeValues">(!)must be ordered from leaf to root</param>
        /// <returns>(!)the very same instance that was passed in</returns>
        public static T GetUpdated<T>(T @object, params JObject[] scopeValues)
        {
            if (scopeValues == null)
                return @object;
            // Start from default values of T so omitted fields in root still have valid defaults
            var combined = JObject.FromObject(@object);
            foreach (var scope in scopeValues.Reverse())
            {
                if (scope != null)
                    combined.Merge(scope, DefaultMergeSettings);
            }
            // Populate the new T() instance directly
            using (var reader = combined.CreateReader())
            {
                JsonSerializer.CreateDefault().Populate(reader, @object);
            }
            return @object;
        }

        private static void pruneMatchingProperties(JObject target, JObject baseline)
        {
            // Iterate over a copy of properties so we can safely remove items during traversal
            foreach (var prop in target.Properties().ToList())
            {
                if (!baseline.TryGetValue(prop.Name, out JToken baselineToken))
                    continue; // Key doesn't exist in parent scopes -> keep it

                if (prop.Value is JObject targetChild && baselineToken is JObject baselineChild)
                {
                    // Recursively prune nested dictionaries
                    pruneMatchingProperties(targetChild, baselineChild);

                    // If all child properties matched and were removed, prune the empty dictionary itself
                    if (!targetChild.HasValues)
                    {
                        prop.Remove();
                    }
                }
                else if (JToken.DeepEquals(prop.Value, baselineToken))
                {
                    // Primitive value matches the inherited effective value -> remove it
                    prop.Remove();
                }
            }
        }

        /// <summary>
        /// Creates a merged JObject by layering all scope JObjects
        /// </summary>
        /// <param name="scopeValues">(!)must be ordered from leaf to root</param>
        /// <returns></returns>
        public static JObject GetCombined(IEnumerable<object> scopeValues)
        {
            return GetCombined(scopeValues.Select(a => a is JObject j ? j : JObject.FromObject(a)));
        }

        /// <summary>
        /// Creates a merged JObject by layering all scope JObjects
        /// </summary>
        /// <param name="scopeValues">(!)must be ordered from leaf to root</param>
        /// <returns></returns>
        public static JObject GetCombined(params object[] scopeValues)
        {
            return GetCombined(scopeValues.Select(a => a is JObject j ? j : JObject.FromObject(a)));
        }

        private static readonly JsonMergeSettings DefaultMergeSettings = new JsonMergeSettings
        {
            MergeArrayHandling = MergeArrayHandling.Replace,
            MergeNullValueHandling = MergeNullValueHandling.Merge
        };

        /// <summary>
        /// Creates a merged JObject by layering all scope JObjects
        /// </summary>
        /// <param name="scopeValues">(!)must be ordered from leaf to root</param>
        /// <returns></returns>
        public static JObject GetCombined(IEnumerable<JObject> scopeValues)
        {
            return GetCombined(scopeValues.ToArray());
        }

        /// <summary>
        /// Creates a merged JObject by layering all scope JObjects
        /// </summary>
        /// <param name="scopeValues">(!)must be ordered from leaf to root</param>
        /// <returns></returns>
        public static JObject GetCombined(params JObject[] scopeValues)
        {
            var combined = new JObject();
            if (scopeValues == null)
                return combined;
            foreach (var scope in scopeValues.Reverse())
            {
                if (scope != null)
                    combined.Merge(scope, DefaultMergeSettings);
            }
            return combined;
        }

        public static JToken GetTokenByPath(this JObject root, IEnumerable<string> path)
        {
            JToken current = root;
            foreach (string key in path)
            {
                if (current is JObject obj && obj.TryGetValue(key, out JToken next))
                    current = next;
                else
                    return null; // Path segment missing or not a dictionary
            }
            return current;
        }

        public static T GetValueByPath<T>(this JObject root, IEnumerable<string> path, T defaultValue = default)
        {
            JToken token = GetTokenByPath(root, path);
            return token is JValue val ? val.ToObject<T>() : defaultValue;
        }

    }
}

