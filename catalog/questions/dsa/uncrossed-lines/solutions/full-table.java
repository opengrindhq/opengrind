class Solution {
    public int maxUncrossedLines(int[] nums1, int[] nums2) {
        int m = nums2.length;
        // best[j] is the answer for the top numbers read so far and the first j bottom numbers.
        int[] best = new int[m + 1];
        for (int x : nums1) {
            int diag = 0;  // the previous answer for one fewer bottom number, from the row above
            for (int j = 1; j <= m; j++) {
                int above = best[j];
                if (x == nums2[j - 1]) {
                    best[j] = diag + 1;
                } else {
                    best[j] = Math.max(above, best[j - 1]);
                }
                diag = above;
            }
        }
        return best[m];
    }
}
