using Newtonsoft.Json;
using System;

namespace MVCPlayWithMe.General
{
    /// <summary>
    /// JSON Converter to serialize long values as strings
    /// Prevents precision loss when long values exceed JavaScript Number.MAX_SAFE_INTEGER (2^53-1)
    ///
    /// Usage:
    /// [JsonConverter(typeof(LongToStringConverter))]
    /// public long itemId { get; set; }
    ///
    /// Result: {"itemId":"1738501933969933344"} instead of {"itemId":1738501933969933300}
    /// </summary>
    public class LongToStringConverter : JsonConverter
    {
        /// <summary>
        /// Check if this converter can handle the type
        /// </summary>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(long) || objectType == typeof(long?);
        }

        /// <summary>
        /// Read JSON value and convert to long
        /// Handles both string and number formats
        /// </summary>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            // Handle nullable long
            if (reader.TokenType == JsonToken.Null)
            {
                if (objectType == typeof(long?))
                    return null;

                throw new JsonSerializationException("Cannot convert null to non-nullable long");
            }

            // JSON value is string - parse to long
            if (reader.TokenType == JsonToken.String)
            {
                string stringValue = (string)reader.Value;

                if (string.IsNullOrEmpty(stringValue))
                {
                    if (objectType == typeof(long?))
                        return null;

                    throw new JsonSerializationException("Cannot convert empty string to long");
                }

                if (long.TryParse(stringValue, out long result))
                    return result;

                throw new JsonSerializationException($"Cannot convert '{stringValue}' to long");
            }

            // JSON value is integer - convert directly
            if (reader.TokenType == JsonToken.Integer)
            {
                return Convert.ToInt64(reader.Value);
            }

            throw new JsonSerializationException($"Unexpected token type: {reader.TokenType}");
        }

        /// <summary>
        /// Write long value to JSON as string
        /// </summary>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
            }
            else
            {
                // Convert long to string to prevent precision loss in JavaScript
                writer.WriteValue(value.ToString());
            }
        }
    }
}
