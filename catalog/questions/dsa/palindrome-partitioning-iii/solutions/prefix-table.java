class Solution {
    public int palindromePartition(String s, int k) {
        int n = s.length();
        int[][] changes = new int[n][n];
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                int inner = length > 2 ? changes[i + 1][j - 1] : 0;
                changes[i][j] = inner + (s.charAt(i) != s.charAt(j) ? 1 : 0);
            }
        }
        final int INF = 1000000;
        int[] best = new int[n + 1];
        Arrays.fill(best, INF);
        for (int i = 1; i <= n; i++) best[i] = changes[0][i - 1];
        for (int pieces = 2; pieces <= k; pieces++) {
            int[] next = new int[n + 1];
            Arrays.fill(next, INF);
            for (int i = pieces; i <= n; i++) {
                for (int t = pieces - 1; t < i; t++) {
                    next[i] = Math.min(next[i], best[t] + changes[t][i - 1]);
                }
            }
            best = next;
        }
        return best[n];
    }
}
