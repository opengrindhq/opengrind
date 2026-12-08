import java.util.ArrayList;
import java.util.List;

/** One flag: its default and its rules in the order they were added. */
class Flag {
    final String name;
    final boolean defaultOn;
    private final List<Rule> rules = new ArrayList<>();

    Flag(String name, boolean defaultOn) {
        this.name = name;
        this.defaultOn = defaultOn;
    }

    boolean evaluate(Context context) {
        for (Rule rule : rules) {
            if (rule.matches(context)) {
                return rule.value;
            }
        }
        return defaultOn;
    }

    void addRule(Rule rule) {
        rules.add(rule);
    }

    void clearRules() {
        rules.clear();
    }
}
