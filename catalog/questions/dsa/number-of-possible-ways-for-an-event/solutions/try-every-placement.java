import java.util.*;

class Solution {
    private static final long MOD = 1_000_000_007L;

    public int numberOfWays(int n, int x, int y) {
        long total = 0;
        // placement[p] is the stage of performer p.
        int[] placement = new int[n];
        Arrays.fill(placement, 1);
        while (true) {
            Set<Integer> used = new HashSet<>();
            for (int stage : placement) used.add(stage);
            int bands = used.size();
            long events = 1;
            for (int band = 0; band < bands; band++) events = events * y % MOD;
            total = (total + events) % MOD;

            // Next placement: count up like the digits of a number.
            int p = n - 1;
            while (p >= 0 && placement[p] == x) placement[p--] = 1;
            if (p < 0) return (int) total;
            placement[p]++;
        }
    }
}
