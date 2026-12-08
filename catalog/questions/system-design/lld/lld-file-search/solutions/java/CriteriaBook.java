import java.util.HashMap;
import java.util.Locale;
import java.util.Map;

/** Keeps every defined criterion under its name. */
class CriteriaBook {
    private final Map<String, Criterion> byName = new HashMap<>();

    boolean defineExtension(String name, String ext) {
        String lower = ext.toLowerCase(Locale.ROOT);
        if (lower.isEmpty()) {
            return false;
        }
        return store(name, new ExtensionIs(lower));
    }

    boolean defineName(String name, String text) {
        String lower = text.toLowerCase(Locale.ROOT);
        if (lower.isEmpty()) {
            return false;
        }
        return store(name, new NameContains(lower));
    }

    boolean defineSize(String name, long minBytes, long maxBytes) {
        if (minBytes < 0 || maxBytes < minBytes) {
            return false;
        }
        return store(name, new SizeBetween(minBytes, maxBytes));
    }

    boolean defineAnd(String name, String first, String second) {
        Criterion a = get(first);
        Criterion b = get(second);
        if (a == null || b == null) {
            return false;
        }
        return store(name, new AndCriterion(a, b));
    }

    boolean defineOr(String name, String first, String second) {
        Criterion a = get(first);
        Criterion b = get(second);
        if (a == null || b == null) {
            return false;
        }
        return store(name, new OrCriterion(a, b));
    }

    boolean defineNot(String name, String other) {
        Criterion inner = get(other);
        if (inner == null) {
            return false;
        }
        return store(name, new NotCriterion(inner));
    }

    Criterion get(String name) {
        return byName.get(name);
    }

    private boolean store(String name, Criterion criterion) {
        if (name.isEmpty() || byName.containsKey(name)) {
            return false;
        }
        byName.put(name, criterion);
        return true;
    }
}
