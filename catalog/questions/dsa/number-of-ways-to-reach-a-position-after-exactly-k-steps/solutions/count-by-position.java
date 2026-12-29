class Solution {
    public int numberOfWays(int startPos, int endPos, int k) {
        final long MOD = 1_000_000_007L;
        // Column k is the start, so the columns cover every position k steps can reach.
        int target = k + endPos - startPos;
        if (target < 0 || target > 2 * k) return 0;
        long[][] ways = new long[k + 1][2 * k + 1];
        ways[0][k] = 1;
        for (int taken = 1; taken <= k; taken++) {
            long[] before = ways[taken - 1];
            long[] now = ways[taken];
            for (int spot = k - taken + 1; spot < k + taken; spot += 2) {
                now[spot - 1] = (now[spot - 1] + before[spot]) % MOD;
                now[spot + 1] = (now[spot + 1] + before[spot]) % MOD;
            }
        }
        return (int) ways[k][target];
    }
}
