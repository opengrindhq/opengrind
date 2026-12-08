class Solution {
    public int minimumChanges(String s, int k) {
        final int INF = 1000000000;
        int n = s.length();
        // cost[l][r] is the fewest changes that make the piece s[l..r-1] a semi-palindrome.
        int[][] cost = new int[n + 1][n + 1];
        for (int[] row : cost) java.util.Arrays.fill(row, INF);
        for (int l = 0; l < n; l++) {
            for (int r = l + 2; r <= n; r++) {
                int length = r - l;
                int best = INF;
                for (int d = 1; d < length; d++) {
                    if (length % d != 0) continue;
                    int m = length / d;
                    int changes = 0;
                    for (int g = 0; g < d; g++) {
                        for (int t = 0; t < m / 2; t++) {
                            if (s.charAt(l + g + t * d) != s.charAt(l + g + (m - 1 - t) * d)) changes++;
                        }
                    }
                    best = Math.min(best, changes);
                }
                cost[l][r] = best;
            }
        }
        int[] prev = new int[n + 1];
        java.util.Arrays.fill(prev, INF);
        prev[0] = 0;
        for (int piece = 0; piece < k; piece++) {
            int[] cur = new int[n + 1];
            java.util.Arrays.fill(cur, INF);
            for (int i = 1; i <= n; i++) {
                for (int p = 0; p < i; p++) {
                    if (prev[p] >= INF || cost[p][i] >= INF) continue;
                    cur[i] = Math.min(cur[i], prev[p] + cost[p][i]);
                }
            }
            prev = cur;
        }
        return prev[n];
    }
}
