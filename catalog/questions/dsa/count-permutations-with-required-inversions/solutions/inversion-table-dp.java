class Solution {
    public int numberOfPermutations(int n, int[][] requirements) {
        final long MOD = 1000000007L;
        int cap = 0;
        for (int[] r : requirements) {
            cap = Math.max(cap, r[1]);
        }
        // required[e] is the inversion count the prefix ending at e must have, or -1 when no requirement ends there.
        int[] required = new int[n];
        Arrays.fill(required, -1);
        for (int[] r : requirements) {
            required[r[0]] = r[1];
        }
        // ways[t]: how many ways the first few values can be placed so the prefix has t inversions.
        long[] ways = new long[cap + 1];
        ways[0] = 1;
        for (int i = 0; i < n; i++) {
            // The value at position i adds between 0 and i inversions.
            long[] prefix = new long[cap + 2];
            for (int t = 0; t <= cap; t++) {
                prefix[t + 1] = (prefix[t] + ways[t]) % MOD;
            }
            long[] fresh = new long[cap + 1];
            for (int t = 0; t <= cap; t++) {
                int low = Math.max(0, t - i);
                fresh[t] = ((prefix[t + 1] - prefix[low]) % MOD + MOD) % MOD;
            }
            if (required[i] >= 0) {
                for (int t = 0; t <= cap; t++) {
                    if (t != required[i]) fresh[t] = 0;
                }
            }
            ways = fresh;
        }
        long total = 0;
        for (long w : ways) {
            total = (total + w) % MOD;
        }
        return (int) total;
    }
}
