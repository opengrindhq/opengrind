class Solution {
    public int maxSideLength(int[][] mat, int threshold) {
        int m = mat.length, n = mat[0].length;
        long[][] prefix = new long[m + 1][n + 1];
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                prefix[i + 1][j + 1] = mat[i][j] + prefix[i][j + 1] + prefix[i + 1][j] - prefix[i][j];
            }
        }
        int low = 0, high = Math.min(m, n);
        while (low < high) {
            int mid = (low + high + 1) / 2;
            if (fits(prefix, m, n, mid, threshold)) {
                low = mid;
            } else {
                high = mid - 1;
            }
        }
        return low;
    }

    private boolean fits(long[][] prefix, int m, int n, int side, int threshold) {
        for (int top = 0; top + side <= m; top++) {
            for (int left = 0; left + side <= n; left++) {
                int bottom = top + side, right = left + side;
                long total = prefix[bottom][right] - prefix[top][right] - prefix[bottom][left] + prefix[top][left];
                if (total <= threshold) {
                    return true;
                }
            }
        }
        return false;
    }
}
