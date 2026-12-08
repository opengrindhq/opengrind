import java.util.ArrayList;
import java.util.List;

/**
 * A version range, as written after a package's name in a list of requirements.
 *
 * A range is one or more conditions separated by spaces, and a version must meet all of them:
 * ">=1.2.0 <2.0.0" is two conditions. "^" and "~" each stand for a pair of conditions.
 */
final class Range {
    private static final String[] OPERATORS = {">=", "<=", ">", "<", "="}; // longest first, so ">=" isn't read as ">"

    record Condition(String operator, Version bound) {}

    static final Range ANY = new Range("*", List.of());

    final String text;                  // as written, or "*" when any version will do
    final List<Condition> conditions;

    Range(String text, List<Condition> conditions) {
        this.text = text;
        this.conditions = conditions;
    }

    /** Whether the version meets every condition. */
    boolean accepts(Version version) {
        for (Condition condition : conditions) {
            if (!meets(version, condition.operator(), condition.bound())) return false;
        }
        return true;
    }

    @Override
    public String toString() {
        return text;
    }

    /** The Range that text such as "^1.4", ">=2.0.0 <3.0.0", "1.2.0" or "*" stands for. Empty text is any version. */
    static Range parse(String text) {
        text = String.join(" ", text.strip().split("\\s+"));
        if (text.isEmpty() || text.equals("*")) return ANY;
        List<Condition> conditions = new ArrayList<>();
        try {
            for (String word : text.split(" ")) conditions.addAll(conditionsOf(word));
        } catch (BadVersion e) {
            throw new IllegalArgumentException("not a range: '" + text + "'", e);
        }
        return new Range(text, conditions);
    }

    /** The conditions one word of a range stands for. */
    private static List<Condition> conditionsOf(String word) {
        if (word.equals("*")) return List.of();
        if (word.startsWith("^")) {
            Version low = Version.parse(word.substring(1));
            // The first number that isn't 0 stays the same, looking no further than the second.
            int keep = low.major() > 0 ? 1 : 2;
            return List.of(new Condition(">=", low), new Condition("<", firstPast(low, keep)));
        }
        if (word.startsWith("~")) {
            Version low = Version.parse(word.substring(1));
            return List.of(new Condition(">=", low), new Condition("<", firstPast(low, 2)));
        }
        for (String operator : OPERATORS) {
            if (word.startsWith(operator)) return List.of(new Condition(operator, Version.parse(word.substring(operator.length()))));
        }
        return List.of(new Condition("=", Version.parse(word)));
    }

    /** The lowest version above `version` whose first `keep` numbers are not all the same as its own. */
    private static Version firstPast(Version version, int keep) {
        int[] numbers = version.numbers.clone();
        numbers[keep] += 1;
        for (int place = keep + 1; place < numbers.length; place++) numbers[place] = 0;
        return new Version(numbers);
    }

    private static boolean meets(Version version, String operator, Version bound) {
        int order = version.compareTo(bound);
        switch (operator) {
            case "=": return order == 0;
            case ">=": return order >= 0;
            case ">": return order > 0;
            case "<=": return order <= 0;
            default: return order < 0;
        }
    }
}
