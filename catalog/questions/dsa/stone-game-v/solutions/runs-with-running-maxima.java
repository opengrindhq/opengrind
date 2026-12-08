class Solution {
    public int stoneGameV(int[] stoneValue) {
        int n = stoneValue.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stoneValue[i];
        // best[l][r]: the most Alice can score from stone l to stone r.
        long[][] best = new long[n][n];
        // leftTop[l][k]: the largest (left sum + best[l][k2]) over cut points k2 from l to k.
        long[][] leftTop = new long[n][n];
        // rightTop[r][k + 1]: the largest (right sum + best[k2 + 1][r]) over cut points k2 from k to r - 1.
        long[][] rightTop = new long[n][n + 1];
        for (int length = 1; length <= n; length++) {
            for (int l = 0; l + length - 1 < n; l++) {
                int r = l + length - 1;
                if (length > 1) {
                    long total = prefix[r + 1] - prefix[l];
                    // Cut points below split leave a lighter left part; from split on it is at least half.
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
                    long value = Long.MIN_VALUE;
                    if (split - 1 >= l) value = Math.max(value, leftTop[l][split - 1]);
                    int firstHeavier = split;
                    if (split <= r - 1 && 2 * (prefix[split + 1] - prefix[l]) == total) {
                        long leftSum = prefix[split + 1] - prefix[l];
                        long rightSum = total - leftSum;
                        value = Math.max(value, Math.max(leftSum + best[l][split], rightSum + best[split + 1][r]));
                        firstHeavier = split + 1;
                    }
                    if (firstHeavier <= r - 1) value = Math.max(value, rightTop[r][firstHeavier + 1]);
                    best[l][r] = value;
                }
                long score = prefix[r + 1] - prefix[l] + best[l][r];
                leftTop[l][r] = (r == l) ? score : Math.max(leftTop[l][r - 1], score);
                rightTop[r][l] = Math.max(rightTop[r][l + 1], score);
            }
        }
        return (int) best[0][n - 1];
    }
}
