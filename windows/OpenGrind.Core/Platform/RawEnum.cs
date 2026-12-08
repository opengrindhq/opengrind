using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// A Swift enum's raw values for a C# enum: each member's name in camelCase (`FollowUps` is `followUps`), or the name its
/// `[JsonStringEnumMemberName]` gives when the Swift raw value is something else. Put `[JsonConverter(typeof(RawEnum<T>))]`
/// on the enum, and JSON reads and writes the raw values; an unknown one is an error, as in Swift.
public sealed class RawEnum<T>() : JsonStringEnumConverter<T>(JsonNamingPolicy.CamelCase, allowIntegerValues: false)
    where T : struct, Enum;

/// `rawValue` and `init(rawValue:)` for enums that use `RawEnum<T>`.
public static class RawEnum
{
    /// `x.rawValue`.
    public static string Of<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>(T value) where T : struct, Enum =>
        Table<T>.ToRaw.TryGetValue(value, out var raw) ? raw : JsonNamingPolicy.CamelCase.ConvertName(value.ToString());

    /// `T(rawValue: raw)`: null for a value no member has.
    public static T? Parse<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>(string? raw) where T : struct, Enum =>
        raw is not null && Table<T>.FromRaw.TryGetValue(raw, out var value) ? value : null;

    /// `T.allCases`, in declaration order.
    public static T[] AllCases<T>() where T : struct, Enum => Enum.GetValues<T>();

    private static class Table<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T> where T : struct, Enum
    {
        public static readonly Dictionary<T, string> ToRaw = Build();
        public static readonly Dictionary<string, T> FromRaw = ToRaw.ToDictionary(pair => pair.Value, pair => pair.Key);

        private static Dictionary<T, string> Build()
        {
            var table = new Dictionary<T, string>();
            foreach (var field in typeof(T).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                var value = (T)field.GetValue(null)!;
                var named = field.GetCustomAttribute<JsonStringEnumMemberNameAttribute>()?.Name;
                table[value] = named ?? JsonNamingPolicy.CamelCase.ConvertName(field.Name);
            }
            return table;
        }
    }
}
