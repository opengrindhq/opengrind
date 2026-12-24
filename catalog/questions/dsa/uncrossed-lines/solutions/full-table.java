class Solution {
    public int maxUncrossedLines(int[] nums1, int[] nums2) {
        int n = nums1.length, m = nums2.length;
        // best[j] is the answer for the top numbers read so far and the first j bottom numbers.
        int[] best = new int[m + 1];
        for (int i = 1; i <= n; i++) {
            int x = nums1[i - 1];
            int nextDiag = 0;  // an empty bottom row allows no lines
            for (int j = 1; j <= m; j++) {
                int y = nums2[j - 1];
                // up and diag are from the row above, left is from this row.
                int diag = nextDiag, up = best[j], left = best[j - 1];
                nextDiag = up;  // best[j] is about to be overwritten
                if (x == y) {
                    // Join the last two numbers.
                    best[j] = diag + 1;
                } else {
                    // Lines from both x and y would cross: leave out x (up) or y (left).
                    best[j] = Math.max(up, left);
                }
            }
        }
        return best[m];
    }
}
