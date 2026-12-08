class Solution {
    public int specialPerm(int[] nums) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        boolean[][] adjacent = new boolean[n][n];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                adjacent[i][j] = i != j && (nums[i] % nums[j] == 0 || nums[j] % nums[i] == 0);
            }
        }
        int full = (1 << n) - 1;
        // ways[mask][last]: orderings of the numbers in mask that end with number last.
        long[][] ways = new long[1 << n][n];
        for (int i = 0; i < n; i++) ways[1 << i][i] = 1;
        for (int mask = 1; mask <= full; mask++) {
            for (int last = 0; last < n; last++) {
                long count = ways[mask][last];
                if (count == 0) continue;
                for (int nxt = 0; nxt < n; nxt++) {
                    if (adjacent[last][nxt] && (mask & (1 << nxt)) == 0) {
                        int next = mask | (1 << nxt);
                        ways[next][nxt] = (ways[next][nxt] + count) % MOD;
                    }
                }
            }
        }
        long total = 0;
        for (int last = 0; last < n; last++) total = (total + ways[full][last]) % MOD;
        return (int) total;
    }
}
