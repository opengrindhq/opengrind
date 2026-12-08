import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Every segment's charges, in the order they were first set, changed while the program runs. */
class RateCard {
    private final Map<String, LinkedHashMap<String, Charge>> segments = new HashMap<>();

    void put(String segment, String name, FeeRule rule) {
        Map<String, Charge> charges = segments.computeIfAbsent(segment, s -> new LinkedHashMap<>());
        Charge charge = charges.get(name);
        if (charge == null) charges.put(name, new Charge(name, rule));
        else charge.rule = rule;
    }

    boolean restrict(String segment, String name, String side) {
        Charge charge = segments.getOrDefault(segment, new LinkedHashMap<>()).get(name);
        if (charge == null) return false;
        charge.side = side;
        return true;
    }

    /** True when every name is a charge of the segment that comes before name's place, or before the end if name is new. */
    boolean comesBefore(String segment, List<String> names, String name) {
        List<String> order = new ArrayList<>(segments.getOrDefault(segment, new LinkedHashMap<>()).keySet());
        int limit = order.contains(name) ? order.indexOf(name) : order.size();
        List<String> earlier = order.subList(0, limit);
        for (String n : names) if (!earlier.contains(n)) return false;
        return true;
    }

    /** The breakdown of one trade under a plan, or null for a segment with no charges. */
    Breakdown price(String segment, String side, long value, Plan plan) {
        Map<String, Charge> charges = segments.get(segment);
        if (charges == null) return null;
        Breakdown sofar = new Breakdown();
        for (Charge charge : charges.values()) {
            if (!charge.appliesTo(side)) continue;
            FeeRule rule = plan.adjust(segment, charge.name, charge.rule);
            sofar.add(charge.name, rule.amount(value, sofar));
        }
        return sofar;
    }
}
