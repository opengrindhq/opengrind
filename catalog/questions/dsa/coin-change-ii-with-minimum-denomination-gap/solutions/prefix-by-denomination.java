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
            // m counts the coins at least gap smaller than ci: the only other coins allowed with ci
            int m = 0;
            while (m < n && c[m] <= ci - gap) m++;
            // row[s]: ways to reach s whose largest coin is ci
            long[] row = new long[target + 1];
            prefix[i + 1] = prefix[i].clone();
            for (int s = ci; s <= target; s++) {
                int left = s - ci;
                long smaller = prefix[m][left];  // one ci, then only coins far enough below it
                long again = row[left];  // one ci, and ci is still the largest of the rest
                row[s] = (smaller + again) % MOD;
                long without = prefix[i][s];  // no ci at all
                long total = (without + row[s]) % MOD;
                prefix[i + 1][s] = total;
            }
        }
        return (int) prefix[n][target];
    }
}
