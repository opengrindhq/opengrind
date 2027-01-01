class Solution {
    public int numberOfPermutations(int n, int[][] requirements) {
        final long MOD = 1000000007L;
        int cap = 0;
        for (int[] r : requirements) {
            cap = Math.max(cap, r[1]);
        }
        // required[e] is the inversion count the values up to position e must have, or -1 when no requirement ends there.
        int[] required = new int[n];
        Arrays.fill(required, -1);
        for (int[] r : requirements) {
            required[r[0]] = r[1];
        }
        // One value alone has no inversions.
        if (required[0] > 0) return 0;
        long[] first = new long[cap + 1];
        first[0] = 1;
        // ways[t]: how many orders of the values so far have t inversions.
        long[] ways = first;
        for (int i = 1; i < n; i++) {
            long[] before = ways;
            ways = new long[cap + 1];
            for (int t = 0; t <= cap; t++) {
                // The value at position i adds between 0 and i inversions, so the values before it had from `low` to t.
                int low = Math.max(0, t - i);
                long found = 0;
                for (int earlier = low; earlier <= t; earlier++) found += before[earlier];
                // Where a requirement ends, only its own count is kept.
                if (required[i] < 0 || t == required[i]) ways[t] = found % MOD;
            }
        }
        long total = 0;
        for (long w : ways) {
            total = (total + w) % MOD;
        }
        return (int) total;
    }
}
