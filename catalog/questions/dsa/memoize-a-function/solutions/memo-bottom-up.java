import java.util.*;

class Memoizer {
    private static final long MOD = 1_000_000_007L;
    private final Map<Integer, Long> cache = new HashMap<>();

    public Memoizer() {
    }

    public long call(int n) {
        if (cache.containsKey(n)) return cache.get(n);
        if (n < 2) {
            cache.put(n, (long) n);
            return n;
        }
        // The recursion would ask for every k from n down to 0, so fill the
        // missing ones from the bottom: same keys, same count, no deep stack.
        for (int k = 0; k <= n; k++) {
            if (!cache.containsKey(k)) {
                long value = k < 2 ? k : (cache.get(k - 1) + cache.get(k - 2)) % MOD;
                cache.put(k, value);
            }
        }
        return cache.get(n);
    }

    public int computeCount() {
        return cache.size();
    }
}
