class Solution {
    public int countGappedCombinations(int[] coins, int target, int gap) {
        final long MOD = 1000000007L;
        int[] c = coins.clone();
        Arrays.sort(c);
        int n = c.length;
        // prefix[j][t]: ways to reach t using only the first j coins, obeying the gap rule
        long[][] prefix = new long[n + 1][target + 1];
        prefix[0][0] = 1;
        for (int i = 0; i < n; i++) {
            int ci = c[i];
            // m counts the coins at least gap smaller than ci: those are the only ones allowed with ci
            int m = 0;
            while (m < n && c[m] <= ci - gap) m++;
            // row[s]: ways to reach s whose largest coin is ci
            long[] row = new long[target + 1];
            for (int s = ci; s <= target; s++) {
                row[s] = (prefix[m][s - ci] + row[s - ci]) % MOD;
            }
            for (int s = 0; s <= target; s++) {
                prefix[i + 1][s] = (prefix[i][s] + row[s]) % MOD;
            }
        }
        return (int) (prefix[n][target] % MOD);
    }
}
