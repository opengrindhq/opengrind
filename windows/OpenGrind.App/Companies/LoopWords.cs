using System.Globalization;

namespace OpenGrind.App;

/// How a company's page says how often things come up, in plain words.
public static class LoopWords
{
    public enum Band { Most, AboutHalf, Sometimes, Rarely }

    /// A kind of round in a legend: "most loops", "sometimes".
    public static string Loops(this Band band) => band switch
    {
        Band.Most => "most loops",
        Band.AboutHalf => "about half",
        Band.Sometimes => "sometimes",
        _ => "rarely",
    };

    /// After a kind's name in a sentence: "behavioural in some".
    public static string InLoops(this Band band) => band switch
    {
        Band.Most => "in most loops",
        Band.AboutHalf => "in about half",
        Band.Sometimes => "sometimes",
        _ => "rarely",
    };

    /// The band for a share of loops, 0...1.
    public static Band BandOf(double share) => share switch
    {
        >= 0.6 => Band.Most,
        >= 0.4 => Band.AboutHalf,
        >= 0.1 => Band.Sometimes,
        _ => Band.Rarely,
    };

    /// How many rounds of a kind an average loop has, when that is a number to say: "one", "one or two". Null under three quarters of one, where
    /// the band says it better.
    public static string? Count(double perLoop)
    {
        if (perLoop < 0.75) return null;
        var whole = (int)Math.Floor(perLoop);
        var fraction = perLoop - whole;
        if (fraction < 0.25) return Word(whole);
        if (fraction >= 0.75) return Word(whole + 1);
        return $"{Word(whole)} or {Word(whole + 1)}";
    }

    private static string Word(int number)
    {
        string[] words = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"];
        return number < words.Length ? words[number] : number.ToString(CultureInfo.InvariantCulture);
    }

    /// A kind that comes up more than once a loop is counted; the rest are said by band.
    public static bool IsCounted(double perLoop) => perLoop >= 1.25;

    /// A kind's mark in a legend: how many a loop has when it is counted, else how often it comes up. Asked inside other rounds it comes up at
    /// least that often.
    public static string Legend(double perLoop, double? inside = null)
    {
        if (IsCounted(perLoop) && Count(perLoop) is { } words) return words;
        if (inside is { } floor) return BandOf(Math.Max(floor, perLoop)).Loops();
        return BandOf(perLoop).Loops();
    }

    /// A kind's questions asked inside rounds of other kinds ("also" on a round, as the catalog builds it).
    public sealed record Inside(string Name, double PerLoop, List<string> Hosts)
    {
        // `PerLoop` is a floor, per loop: the kind's own rounds, plus one in five of every round that carries it. The catalog lists a kind as
        // "also" in a round only when it is in at least a fifth of that kind's rounds (`ALSO_SHARE` in `jobs/publish/loops.py`), and does not
        // keep the exact share, so this never says more than the reports back up. `Hosts` are the kinds of round it is asked inside, the most
        // frequent first.
    }

    /// The share of a host kind's rounds a listed "also" kind is known to be in.
    public const double InsideShare = 0.2;

    /// Which kinds are asked inside other rounds, and how often: one entry per such kind, in order of first host. "Other" says nothing to
    /// prepare for and is left out.
    public static List<Inside> InsideKinds(IReadOnlyList<(string Name, double PerLoop, List<string> Also)> kinds)
    {
        var order = new List<string>();
        var floors = new Dictionary<string, double>();
        var hosts = new Dictionary<string, List<string>>();
        foreach (var kind in kinds)
        {
            foreach (var name in kind.Also)
            {
                if (name == kind.Name || name == "Other") continue;
                if (!floors.ContainsKey(name))
                {
                    order.Add(name);
                    floors[name] = kinds.Where(k => k.Name == name).Sum(k => k.PerLoop);
                }
                floors[name] += InsideShare * kind.PerLoop;
                if (!hosts.TryGetValue(name, out var list)) hosts[name] = list = [];
                if (!list.Contains(kind.Name)) list.Add(kind.Name);
            }
        }
        return [.. order.Select(name => new Inside(name, floors.GetValueOrDefault(name), hosts.GetValueOrDefault(name) ?? []))];
    }

    /// Under a round's name: "Also asks behavioural questions". Null when the round carries nothing else.
    public static string? AlsoAsks(IReadOnlyList<string> names)
    {
        var named = names.Where(n => n != "Other").ToList();
        if (named.Count == 0) return null;
        return "Also asks " + List(named.Select(Plain).ToList()) + " questions";
    }

    /// A kind's name as a plain word before "questions": "behavioural", "system design"; a name in capitals stays ("SQL").
    private static string Plain(string name) => name.Length > 1 && char.IsUpper(name[1]) ? name : name.ToLowerInvariant();

    /// "Usually one or two DSA rounds, then System Design and Build": the kinds that come up about every loop, or more. Null when none do.
    public static string? Headline(IReadOnlyList<(string Name, double PerLoop)> kinds)
    {
        string? Rounds((string Name, double PerLoop) kind) => Count(kind.PerLoop) is { } count ? $"{count} {Lowered(kind.Name)} {(count == "one" ? "round" : "rounds")}" : null;
        var many = kinds.Where(k => IsCounted(k.PerLoop)).Select(Rounds).OfType<string>().ToList();
        var once = kinds.Where(k => !IsCounted(k.PerLoop) && Count(k.PerLoop) is not null).ToList();
        if (many.Count == 0) return once.Count == 0 ? null : "Usually " + List(once.Select(Rounds).OfType<string>().ToList());
        return "Usually " + List(many) + (once.Count == 0 ? "" : ", then " + List(once.Select(k => Lowered(k.Name)).ToList()));
    }

    /// "Usually 4 rounds in all. Build comes up in most loops, Behavioural sometimes.": the rest of the loop, which the headline leaves out. Kinds
    /// that come up rarely are in the legend only. A kind asked inside other rounds is said once, as questions ("Behavioural questions come up in
    /// most loops, inside the DSA and System Design rounds"), not also as a round of its own.
    public static string? Detail(double? rounds, IReadOnlyList<(string Name, double PerLoop)> kinds, IReadOnlyList<Inside>? inside = null)
    {
        inside ??= [];
        var sentences = new List<string>();
        var insideNames = inside.Select(i => i.Name).ToHashSet();
        if (rounds is { } r) sentences.Add($"Usually {RoundsText(r)} {(RoundsText(r) == "1" ? "round" : "rounds")} in all.");
        var rest = kinds.Where(k => Count(k.PerLoop) is null && BandOf(k.PerLoop) != Band.Rarely && !insideNames.Contains(k.Name)).ToList();
        if (rest.Count > 0)
        {
            var first = rest[0];
            var others = rest.Skip(1).Select(k => $"{Lowered(k.Name)} {BandOf(k.PerLoop).InLoops()}");
            sentences.Add(string.Join(", ", new[] { Cap(first.Name) + " comes up " + BandOf(first.PerLoop).InLoops() }.Concat(others)) + ".");
        }
        foreach (var item in inside.Where(i => BandOf(i.PerLoop) != Band.Rarely))
        {
            var hosts = List(item.Hosts.Select(Lowered).ToList()) + (item.Hosts.Count == 1 ? " round" : " rounds");
            sentences.Add($"{Cap(item.Name)} questions come up {BandOf(item.PerLoop).InLoops()}, inside the {hosts}.");
        }
        return sentences.Count == 0 ? null : string.Join(" ", sentences);
    }

    /// "4", or "4½": the median of whole loops can fall between two.
    public static string RoundsText(double value)
    {
        var halves = Math.Round(value * 2, MidpointRounding.AwayFromZero);
        var whole = (int)(halves / 2);
        return halves % 2 == 0 ? whole.ToString(CultureInfo.InvariantCulture) : $"{whole}½";
    }

    /// "a, b and c".
    public static string List(IReadOnlyList<string> parts)
    {
        if (parts.Count <= 1) return parts.FirstOrDefault() ?? "";
        return string.Join(", ", parts.Take(parts.Count - 1)) + " and " + parts[^1];
    }

    /// A kind's name inside a sentence: "Machine learning" is "machine learning"; a category's name keeps its case.
    public static string Lowered(string name)
    {
        if (new[] { "DSA", "Build", "System Design", "SQL", "Behavioural", "Fundamentals" }.Contains(name)) return name;
        var lowerSecond = name.Length < 2 || char.IsLower(name[1]);
        return lowerSecond ? char.ToLowerInvariant(name[0]) + name[1..] : name;
    }

    private static string Cap(string name) => name.Length == 0 ? name : char.ToUpperInvariant(name[0]) + name[1..];
}
