using Newtonsoft.Json;

namespace MVCPlayWithMe.General
{
    /// <summary>
    /// JSON Helper with custom converters
    /// Dùng để serialize/deserialize với long values as strings
    /// </summary>
    public static class JsonHelper
    {
        /// <summary>
        /// JsonSerializerSettings mặc định có LongToStringConverter
        /// </summary>
        public static JsonSerializerSettings DefaultSettings
        {
            get
            {
                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                // Add custom converters
                settings.Converters.Add(new LongToStringConverter());
                settings.Converters.Add(new LongListToStringListConverter());

                return settings;
            }
        }

        /// <summary>
        /// Serialize object to JSON với long values as strings
        /// </summary>
        public static string SerializeObject(object obj, Formatting formatting = Formatting.None)
        {
            return JsonConvert.SerializeObject(obj, formatting, DefaultSettings);
        }

        /// <summary>
        /// Deserialize JSON to object với long values từ strings
        /// </summary>
        public static T DeserializeObject<T>(string json)
        {
            return JsonConvert.DeserializeObject<T>(json, DefaultSettings);
        }
    }
}
