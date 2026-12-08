import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.TreeMap;

/** The rules by id, and the one place that makes a rule from its kind. */
class RuleSet {
    private final Map<String, Rule> rules = new TreeMap<>();

    boolean add(String id, String effect, String kind, String resource, String action, long lo, long hi) {
        boolean validEffect = effect.equals("allow") || effect.equals("deny");
        if (id.isEmpty() || rules.containsKey(id) || !validEffect || resource.isEmpty() || action.isEmpty()) {
            return false;
        }
        Condition condition;
        if (kind.equals("owner")) {
            condition = new OwnerOnly();
        } else if (kind.equals("hours")) {
            if (lo < 0 || lo > 1440 || hi < 0 || hi > 1440) {
                return false;
            }
            condition = new DuringHours((int) lo, (int) hi);
        } else {
            return false;
        }
        rules.put(id, new Rule(id, effect.equals("allow"), resource, action, condition));
        return true;
    }

    boolean remove(String id) {
        return rules.remove(id) != null;
    }

    List<Rule> applicable(Request request) {
        List<Rule> hits = new ArrayList<>();
        for (Rule rule : rules.values()) {
            if (rule.applies(request)) {
                hits.add(rule);
            }
        }
        return hits;
    }
}
