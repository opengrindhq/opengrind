import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Limiter {
    private final long window;
    private final Tiers tiers;
    private final Map<String, WindowRule> rules = new HashMap<>();
    private WindowRule rule;
    private final Map<String, List<Long>> history = new HashMap<>(); // key -> times of allowed requests, oldest first

    Limiter(int limit, long window) {
        this.window = window;
        this.tiers = new Tiers(limit);
        rules.put("fixed", new FixedWindow());
        rules.put("sliding", new SlidingWindow());
        rule = rules.get("fixed");
    }

    boolean allow(String key, long at) {
        int limit = tiers.limitFor(key);
        List<Long> times = timesOf(key, at);
        if (limit <= 0 || rule.used(times, at, window) >= limit) {
            return false;
        }
        times.add(at);
        return true;
    }

    int remaining(String key, long at) {
        int limit = tiers.limitFor(key);
        if (limit <= 0) {
            return 0;
        }
        int used = rule.used(timesOf(key, at), at, window);
        return Math.max(0, limit - used);
    }

    long retryAfter(String key, long at) {
        int limit = tiers.limitFor(key);
        if (limit <= 0) {
            return -1;
        }
        WindowRule chosen = rule; // read once, so both questions go to the same rule
        List<Long> times = timesOf(key, at);
        if (chosen.used(times, at, window) < limit) {
            return 0;
        }
        return chosen.wait(times, at, window, limit);
    }

    void defineTier(String tier, int limit) {
        tiers.define(tier, limit);
    }

    boolean assignTier(String key, String tier) {
        return tiers.assign(key, tier);
    }

    boolean setAlgorithm(String name) {
        WindowRule chosen = rules.get(name);
        if (chosen == null) {
            return false;
        }
        rule = chosen;
        return true;
    }

    /** The caller's history without the times too old to count again. Calls arrive in time order. */
    private List<Long> timesOf(String key, long at) {
        List<Long> times = history.computeIfAbsent(key, k -> new ArrayList<>());
        int old = 0;
        while (old < times.size() && times.get(old) <= at - window) {
            old++;
        }
        times.subList(0, old).clear();
        return times;
    }
}
