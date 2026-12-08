import java.util.HashMap;
import java.util.Map;

/** Who voted what on which id. It knows nothing about the kind of post. */
class Votes {
    private final Map<String, Map<String, Integer>> byTarget = new HashMap<>();

    boolean cast(String user, String target, int value) {
        Map<String, Integer> voters = byTarget.computeIfAbsent(target, k -> new HashMap<>());
        Integer old = voters.get(user);
        if (old != null && old == value) {
            return false;
        }
        voters.put(user, value);
        return true;
    }

    boolean retract(String user, String target) {
        Map<String, Integer> voters = byTarget.get(target);
        return voters != null && voters.remove(user) != null;
    }

    int score(String target) {
        Map<String, Integer> voters = byTarget.get(target);
        int sum = 0;
        if (voters != null) {
            for (int value : voters.values()) {
                sum += value;
            }
        }
        return sum;
    }
}
