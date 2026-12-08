class Solution {
    // Fewest flips so that every run in the result is at most `limit` long.
    private static int flipsForLimit(String s, int limit) {
        int n = s.length();
        // mis[v][k]: how many of the first k characters differ from v.
        int[][] mis = new int[2][n + 1];
        for (int k = 0; k < n; k++) {
            mis[0][k + 1] = mis[0][k] + (s.charAt(k) == '1' ? 1 : 0);
            mis[1][k + 1] = mis[1][k] + (s.charAt(k) == '0' ? 1 : 0);
        }
        // dp[v][i]: fewest flips for the first i characters, when the last block has value v.
        int[][] dp = new int[2][n + 1];
        // key[v][a] = dp[1 - v][a] - mis[v][a], for a block that starts at a and has value v.
        int[][] key = new int[2][n + 1];
        // A sliding window of block starts for each value, kept as a queue of indices.
        int[][] queue = new int[2][n + 1];
        int[] head = new int[2];
        int[] tail = new int[2];
        queue[0][tail[0]++] = 0;
        queue[1][tail[1]++] = 0;
        for (int i = 1; i <= n; i++) {
            int a = i - 1;
            for (int v = 0; v < 2; v++) {
                if (a > 0) {
                    key[v][a] = dp[1 - v][a] - mis[v][a];
                    while (tail[v] > head[v] && key[v][queue[v][tail[v] - 1]] >= key[v][a]) {
                        tail[v]--;
                    }
                    queue[v][tail[v]++] = a;
                }
                while (queue[v][head[v]] < i - limit) {
                    head[v]++;
                }
                dp[v][i] = mis[v][i] + key[v][queue[v][head[v]]];
            }
        }
        return Math.min(dp[0][n], dp[1][n]);
    }

    public int minLength(String s, int numOps) {
        // Fewer flips are needed as the limit grows, so binary search the smallest affordable limit.
        int lo = 1;
        int hi = s.length();
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (flipsForLimit(s, mid) <= numOps) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }
}
