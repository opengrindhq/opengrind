import java.util.HashMap;
import java.util.Map;

class Tiers {
    private final int defaultLimit;
    private final Map<String, Integer> limits = new HashMap<>();
    private final Map<String, String> tierOf = new HashMap<>();

    Tiers(int defaultLimit) {
        this.defaultLimit = defaultLimit;
    }

    void define(String tier, int limit) {
        limits.put(tier, limit);
    }

    boolean assign(String key, String tier) {
        if (!limits.containsKey(tier)) {
            return false;
        }
        tierOf.put(key, tier);
        return true;
    }

    int limitFor(String key) {
        String tier = tierOf.get(key);
        return tier == null ? defaultLimit : limits.get(tier);
    }
}
