import java.util.*;
import java.util.function.Function;

class Memoizer {
    private static final long MOD = 1_000_000_007L;
    // Keyed by the whole argument list, so f(1, 2) and f(2, 1) differ.
    private final Map<List<Integer>, Long> cache = new HashMap<>();
    private int count = 0;
    private final Function<List<Integer>, Long> fib = args -> {
        int n = args.get(0);
        if (n < 2) return (long) n;
        return (memo(List.of(n - 1)) + memo(List.of(n - 2))) % MOD;
    };

    public Memoizer() {
    }

    private long memo(List<Integer> args) {
        Long stored = cache.get(args);
        if (stored != null) return stored;
        count++;
        long result = fib.apply(args);
        cache.put(args, result);
        return result;
    }

    public long call(int n) {
        return memo(List.of(n));
    }

    public int computeCount() {
        return count;
    }
}
