import java.util.HashMap;
import java.util.Map;

/** Which merge rule applies at each exact path, and the default for the rest. */
class Rules {
    private final Map<String, MergeRule> modes = new HashMap<>();
    private final Map<String, MergeRule> byPath = new HashMap<>();
    private MergeRule fallback;

    Rules() {
        MergeRule overwrite = new Overwrite();
        modes.put("overwrite", overwrite);
        modes.put("append", new Append(overwrite));
        modes.put("keep", new Keep());
        fallback = overwrite;
    }

    boolean set(String path, String mode) {
        MergeRule rule = modes.get(mode);
        if (rule == null) {
            return false;
        }
        if (path.isEmpty()) {
            fallback = rule;
            return true;
        }
        if (PathText.split(path) == null) {
            return false;
        }
        byPath.put(path, rule);
        return true;
    }

    MergeRule ruleFor(String path) {
        return byPath.getOrDefault(path, fallback);
    }
}
