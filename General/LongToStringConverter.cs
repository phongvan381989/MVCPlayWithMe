using Newtonsoft.Json;
using System;
using System.Collections.Generic;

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

    /// <summary>
    /// JSON Converter to serialize List&lt;long&gt; as array of strings
    /// Prevents precision loss when long values exceed JavaScript Number.MAX_SAFE_INTEGER (2^53-1)
    ///
    /// Usage:
    /// [JsonConverter(typeof(LongListToStringListConverter))]
    /// public List&lt;long&gt; listModelId { get; set; }
    ///
    /// Result: {"listModelId":["1738501933969933344","1738501933969933345"]}
    /// instead of {"listModelId":[1738501933969933300,1738501933969933300]}
    /// </summary>
    public class LongListToStringListConverter : JsonConverter
    {
        /// <summary>
        /// Always allow reading
        /// </summary>
        public override bool CanRead => true;

        /// <summary>
        /// Always allow writing
        /// </summary>
        public override bool CanWrite => true;

        /// <summary>
        /// Check if this converter can handle the type
        /// </summary>
        public override bool CanConvert(Type objectType)
        {
            // Check for List<long> and all its variations
            if (objectType == typeof(List<long>) || objectType == typeof(List<long?>))
                return true;

            // Check if it's IList<long> or IEnumerable<long>
            if (objectType.IsGenericType)
            {
                var genericType = objectType.GetGenericTypeDefinition();
                var genericArg = objectType.GetGenericArguments()[0];

                if ((genericArg == typeof(long) || genericArg == typeof(long?)) &&
                    (genericType == typeof(List<>) ||
                     genericType == typeof(IList<>) ||
                     genericType == typeof(IEnumerable<>) ||
                     genericType == typeof(ICollection<>)))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Read JSON array and convert to List&lt;long&gt;
        /// Handles both string array and number array formats
        /// </summary>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            // Handle null
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            // Must be array
            if (reader.TokenType != JsonToken.StartArray)
            {
                throw new JsonSerializationException($"Expected array, got {reader.TokenType}");
            }

            var list = new List<long>();

            // Read each element in array
            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.EndArray)
                {
                    break;
                }

                // Handle null element (skip for non-nullable)
                if (reader.TokenType == JsonToken.Null)
                {
                    if (objectType == typeof(List<long?>))
                    {
                        // For List<long?>, we can't add null to List<long>
                        // Skip null elements for now
                        continue;
                    }
                    throw new JsonSerializationException("Cannot convert null element to non-nullable long");
                }

                // JSON element is string - parse to long
                if (reader.TokenType == JsonToken.String)
                {
                    string stringValue = (string)reader.Value;
                    if (long.TryParse(stringValue, out long result))
                    {
                        list.Add(result);
                    }
                    else
                    {
                        throw new JsonSerializationException($"Cannot convert '{stringValue}' to long");
                    }
                }
                // JSON element is integer - convert directly
                else if (reader.TokenType == JsonToken.Integer)
                {
                    list.Add(Convert.ToInt64(reader.Value));
                }
                else
                {
                    throw new JsonSerializationException($"Unexpected token type in array: {reader.TokenType}");
                }
            }

            return list;
        }

        /// <summary>
        /// Write List&lt;long&gt; to JSON as array of strings
        /// </summary>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            var list = value as List<long>;
            if (list == null)
            {
                throw new JsonSerializationException("Value is not a List<long>");
            }

            // Write array start
            writer.WriteStartArray();

            // Write each long as string
            foreach (var item in list)
            {
                writer.WriteValue(item.ToString());
            }

            // Write array end
            writer.WriteEndArray();
        }
    }
}
