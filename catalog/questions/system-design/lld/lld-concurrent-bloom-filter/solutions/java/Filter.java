import java.util.HashMap;
import java.util.Map;
import java.util.TreeMap;

/** Plans an add, applies it to the bit store, and answers checks. */
class Filter {
    private final int bits;
    private final int hashes;
    private final BitStore store;
    private final Map<String, Pending> pending = new HashMap<>();
    private HashStrategy strategy = new Polynomial();

    Filter(int bits, int hashes) {
        this.bits = Math.max(1, Math.min(1000000, bits));
        this.hashes = Math.max(1, Math.min(32, hashes));
        this.store = new BitStore(this.bits);
    }

    private Pending plan(String item) {
        if (item.isEmpty()) {
            return null;
        }
        Map<Integer, Integer> masks = new TreeMap<>();
        for (int p : strategy.positions(item, bits, hashes)) {
            masks.merge(p / 8, 1 << (p % 8), (a, b) -> a | b);
        }
        Map<Integer, Integer> seen = new TreeMap<>();
        for (int word : masks.keySet()) {
            seen.put(word, store.get(word));
        }
        return new Pending(masks, seen);
    }

    private int applyPlan(Pending plan) {
        int newly = 0;
        for (Map.Entry<Integer, Integer> entry : plan.masks.entrySet()) {
            int word = entry.getKey();
            newly += store.setBits(word, entry.getValue(), plan.seen.get(word));
        }
        return newly;
    }

    int add(String item) {
        Pending plan = plan(item);
        return plan == null ? 0 : applyPlan(plan);
    }

    boolean begin(String thread, String item) {
        if (pending.containsKey(thread)) {
            return false;
        }
        Pending plan = plan(item);
        if (plan == null) {
            return false;
        }
        pending.put(thread, plan);
        return true;
    }

    int finish(String thread) {
        Pending plan = pending.remove(thread);
        return plan == null ? -1 : applyPlan(plan);
    }

    boolean mightContain(String item) {
        if (item.isEmpty()) {
            return false;
        }
        for (int p : strategy.positions(item, bits, hashes)) {
            if (!store.has(p)) {
                return false;
            }
        }
        return true;
    }

    int bitsSet() {
        return store.countSet();
    }

    int retries() {
        return store.retries();
    }

    int falseAlarmPpm() {
        return Sizing.falseAlarmPpm(store.countSet(), bits, hashes);
    }

    boolean setHashing(String name) {
        if (!pending.isEmpty() || store.countSet() > 0) {
            return false;
        }
        HashStrategy next = "polynomial".equals(name) ? new Polynomial() : "sum".equals(name) ? new SumHash() : null;
        if (next == null) {
            return false;
        }
        strategy = next;
        return true;
    }
}
