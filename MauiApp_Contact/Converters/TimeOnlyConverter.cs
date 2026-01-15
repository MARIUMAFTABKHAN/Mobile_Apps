using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MauiApp_Contact.Converters
{
    public class TimeSpanConverter : JsonConverter<TimeSpan>
    {
        public override TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return TimeSpan.Parse(reader.GetString() ?? throw new JsonException("Time string is null"));
        }

        public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
        {
            // Format as HH:mm:ss
            writer.WriteStringValue(value.ToString(@"hh\:mm\:ss"));
        }
    }
}
