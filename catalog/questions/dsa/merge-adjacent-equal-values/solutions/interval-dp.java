class Solution {
    public int minFinalLength(int[] values) {
        int n = values.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + values[i];
        boolean[][] can = new boolean[n][n];
        for (int i = 0; i < n; i++) can[i][i] = true;
        for (int len = 2; len <= n; len++) {
            for (int i = 0; i + len <= n; i++) {
                int j = i + len - 1;
                long total = prefix[j + 1] - prefix[i];
                // The values are positive, so at most one cut gives equal sums. -1 means none does.
                int cut = -1;
                for (int k = i; k < j; k++) {
                    long leftSum = prefix[k + 1] - prefix[i];
                    long rightSum = total - leftSum;
                    if (leftSum == rightSum) {
                        cut = k;
                        break;
                    }
                }
                if (cut >= 0) can[i][j] = can[i][cut] && can[cut + 1][j];
            }
        }
        int INF = 1000000000;
        int[] best = new int[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int end = 1; end <= n; end++) {
            for (int start = 0; start < end; start++) {
                if (can[start][end - 1]) {
                    int pieces = best[start] + 1;
                    best[end] = Math.min(best[end], pieces);
                }
            }
        }
        return best[n];
    }
}
