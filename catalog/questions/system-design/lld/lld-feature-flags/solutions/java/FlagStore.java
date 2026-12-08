import java.util.LinkedHashMap;
import java.util.Map;

/** Owns the flags by name and turns an unknown flag into the safe answer. */
class FlagStore {
    private final Map<String, Flag> flags = new LinkedHashMap<>();

    boolean define(String name, boolean defaultOn) {
        if (name.isEmpty() || flags.containsKey(name)) {
            return false;
        }
        flags.put(name, new Flag(name, defaultOn));
        return true;
    }

    boolean isOn(String flagName, Context context) {
        Flag flag = flags.get(flagName);
        return flag != null && flag.evaluate(context);
    }

    boolean addRule(String flagName, Condition condition, boolean value) {
        Flag flag = flags.get(flagName);
        if (flag == null || condition == null) {
            return false;
        }
        flag.addRule(new Rule(condition, value));
        return true;
    }

    boolean clearRules(String flagName) {
        Flag flag = flags.get(flagName);
        if (flag == null) {
            return false;
        }
        flag.clearRules();
        return true;
    }
}
