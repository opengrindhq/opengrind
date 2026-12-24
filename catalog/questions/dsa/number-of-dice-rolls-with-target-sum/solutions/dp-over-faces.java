class Solution {
    public int numRollsToTarget(int n, int k, int target) {
        final long MOD = 1_000_000_007L;
        // table[d][s] is the number of ways d dice can show a total of s.
        long[][] table = new long[n + 1][target + 1];
        table[0][0] = 1;
        for (int d = 1; d <= n; d++) {
            long[] before = table[d - 1];
            for (int s = 0; s <= target; s++) {
                // The last die shows a face from 1 to top: no more than k, and no more than the total itself.
                int top = Math.min(k, s);
                long total = 0;
                for (int face = 1; face <= top; face++) {
                    total += before[s - face];
                }
                table[d][s] = total % MOD;
            }
        }
        return (int) table[n][target];
    }
}
