import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** A customer's plan: for some charges, a fixed amount or a cap in place of the usual rule. */
class Plan {
    private final Map<List<String>, Long> flats = new HashMap<>();
    private final Map<List<String>, Long> caps = new HashMap<>();

    void flat(String segment, String charge, long cents) {
        List<String> key = List.of(segment, charge);
        caps.remove(key);
        flats.put(key, cents);
    }

    void cap(String segment, String charge, long cents) {
        List<String> key = List.of(segment, charge);
        flats.remove(key);
        caps.put(key, cents);
    }

    /** The rule this plan uses for a charge, given the rule the rate card has for it. */
    FeeRule adjust(String segment, String charge, FeeRule base) {
        List<String> key = List.of(segment, charge);
        if (flats.containsKey(key)) return new FlatFee(flats.get(key));
        if (caps.containsKey(key)) return new CappedFee(base, caps.get(key));
        return base;
    }
}
