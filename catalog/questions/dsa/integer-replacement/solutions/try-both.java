import java.util.HashMap;
import java.util.Map;

class Solution {
    private final Map<Long, Integer> memo = new HashMap<>();

    public int integerReplacement(int n) {
        memo.put(1L, 0);
        return fewest(n);
    }

    // m is a long because it can be one more than Integer.MAX_VALUE.
    private int fewest(long m) {
        if (memo.containsKey(m)) {
            return memo.get(m);
        }
        int rest;
        if (m % 2 == 0) {
            rest = fewest(m / 2);
        } else {
            int down = fewest(m - 1);
            int up = fewest(m + 1);
            rest = Math.min(down, up);
        }
        int best = rest + 1;
        memo.put(m, best);
        return best;
    }
}
