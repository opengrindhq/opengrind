import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Keeps the rules in the order they were added. */
class RuleBook {
    private final Map<String, RuleSlot> slots = new LinkedHashMap<>();
    private final RuleKinds kinds = new RuleKinds();

    boolean add(String ruleId, String kind, List<String> params) {
        if (ruleId.isEmpty() || slots.containsKey(ruleId)) {
            return false;
        }
        Rule rule = kinds.make(kind, params);
        if (rule == null) {
            return false;
        }
        slots.put(ruleId, new RuleSlot(ruleId, rule));
        return true;
    }

    RuleSlot get(String ruleId) {
        return slots.get(ruleId);
    }

    List<RuleSlot> all() {
        return new ArrayList<>(slots.values());
    }

    boolean setOn(String ruleId, boolean on) {
        RuleSlot slot = slots.get(ruleId);
        if (slot == null || slot.on == on) {
            return false;
        }
        slot.on = on;
        return true;
    }
}
