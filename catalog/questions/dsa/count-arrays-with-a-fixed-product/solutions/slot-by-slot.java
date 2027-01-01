import java.util.*;

class Solution {
    private static final long MOD = 1_000_000_007L;

    public int[] waysToFillArray(int[][] queries) {
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int n = queries[q][0], k = queries[q][1];
            List<Integer> divisors = new ArrayList<>();
            Map<Integer, Long> counts = new HashMap<>();
            for (int d = 1; d <= k; d++) {
                if (k % d == 0) {
                    divisors.add(d);
                    counts.put(d, 1L); // one slot: it must hold the product itself
                }
            }
            for (int slots = 2; slots <= n; slots++) {
                Map<Integer, Long> newCounts = new HashMap<>();
                for (int product : divisors) {
                    long total = 0;
                    for (int last : divisors) {
                        // The newest slot holds last, so the other slots multiply to left.
                        if (product % last == 0) {
                            int left = product / last;
                            total += counts.get(left);
                        }
                    }
                    newCounts.put(product, total % MOD);
                }
                counts = newCounts;
            }
            answers[q] = (int) (long) counts.get(k);
        }
        return answers;
    }
}
