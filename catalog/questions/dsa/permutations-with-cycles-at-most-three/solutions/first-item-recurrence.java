class Solution {
    public int countPermutations(int n) {
        final long MOD = 1_000_000_007L;
        long[] ways = new long[n + 1];  // ways[k]: how many permutations of k items count
        ways[0] = 1;                    // no items: one way, do nothing
        for (int i = 1; i <= n; i++) {
            long partners = i - 1;                   // where item i can move to
            long orders = partners * (i - 2) % MOD;  // and then where that item can move to
            long less1 = ways[i - 1];
            long less2 = i >= 2 ? ways[i - 2] : 0;
            long less3 = i >= 3 ? ways[i - 3] : 0;
            long pairs = partners * less2 % MOD;
            long threes = orders * less3 % MOD;
            long total = (less1 + pairs + threes) % MOD;
            ways[i] = total;
        }
        return (int) ways[n];
    }
}
