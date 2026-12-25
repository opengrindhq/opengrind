class Solution {
    public int maxDotProduct(int[] nums1, int[] nums2) {
        int n = nums1.length, m = nums2.length;
        int[][] chain = new int[n][m]; // chain[i][j]: the best score whose last pair is (i, j)
        int best = Integer.MIN_VALUE;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int product = nums1[i] * nums2[j];
                int before = 0; // adding nothing is always allowed
                for (int p = 0; p < i; p++) {
                    for (int q = 0; q < j; q++) {
                        before = Math.max(before, chain[p][q]);
                    }
                }
                chain[i][j] = product + before;
                best = Math.max(best, chain[i][j]);
            }
        }
        return best;
    }
}
