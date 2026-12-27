class Solution {
    public int stoneGameV(int[] stoneValue) {
        int n = stoneValue.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stoneValue[i];
        // best[l][r]: the most Alice can still score when stones l to r are left.
        // The worth of a run is its total plus its best: what Alice gains by keeping it.
        long[][] best = new long[n][n];
        // leftTop[l][r]: the largest worth of a run that starts at l and ends at r or before.
        long[][] leftTop = new long[n][n];
        // rightTop[r][l]: the largest worth of a run that ends at r and starts at l or after.
        long[][] rightTop = new long[n][n];
        for (int i = 0; i < n; i++) {
            leftTop[i][i] = stoneValue[i];
            rightTop[i][i] = stoneValue[i];
        }
        for (int length = 2; length <= n; length++) {
            for (int l = 0; l + length - 1 < n; l++) {
                int r = l + length - 1;
                long total = prefix[r + 1] - prefix[l];
                // Cuts before split leave a lighter left part, and from split on it is at least half.
                int lo = l, hi = r - 1;
                while (lo < hi) {
                    int mid = (lo + hi) / 2;
                    if (2 * (prefix[mid + 1] - prefix[l]) >= total) {
                        hi = mid;
                    } else {
                        lo = mid + 1;
                    }
                }
                int split = lo;
                if (2 * (prefix[split + 1] - prefix[l]) < total) split = r;
                // A worth is at least 1, so 0 means there is no such cut.
                long keepLeft = split > l ? leftTop[l][split - 1] : 0;
                long tie = 0;
                int firstHeavier = split;
                if (split < r && 2 * (prefix[split + 1] - prefix[l]) == total) {
                    long half = prefix[split + 1] - prefix[l];
                    tie = half + Math.max(best[l][split], best[split + 1][r]);
                    firstHeavier = split + 1;
                }
                long keepRight = firstHeavier < r ? rightTop[r][firstHeavier + 1] : 0;
                long most = Math.max(keepLeft, Math.max(tie, keepRight));
                best[l][r] = most;
                long worth = total + most;
                leftTop[l][r] = Math.max(leftTop[l][r - 1], worth);
                rightTop[r][l] = Math.max(rightTop[r][l + 1], worth);
            }
        }
        return (int) best[0][n - 1];
    }
}
