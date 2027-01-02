import java.util.Arrays;

class Solution {
    public int countMultisets(int n, int k) {
        final long MOD = 1000000007L;
        // ways[kinds][room]: purchases of at most room items from the first kinds kinds, buying nothing included.
        long[][] ways = new long[n + 1][k + 1];
        for (long[] row : ways) Arrays.fill(row, 1);
        for (int kinds = 1; kinds <= n; kinds++) {
            for (int room = 1; room <= k; room++) {
                long above = ways[kinds - 1][room];
                long left = ways[kinds][room - 1];
                long found = (above + left) % MOD;
                ways[kinds][room] = found;
            }
        }
        long answer = (ways[n][k] - 1 + MOD) % MOD;
        return (int) answer;
    }
}
