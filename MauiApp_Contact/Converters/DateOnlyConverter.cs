using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MauiApp_Contact.Converters
{
    public class DateOnlyConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? dateStr = reader.GetString();
            return DateTime.Parse(dateStr!); // Assumes incoming string is "yyyy-MM-dd"
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString("yyyy-MM-dd")); // Only date part
        }
    }
}
