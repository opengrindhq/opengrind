class Solution {
    public int findLength(int[] nums1, int[] nums2) {
        int m = nums2.length;
        int best = 0;
        int[] prev = new int[m + 1];
        int[] cur = new int[m + 1];
        for (int a : nums1) {
            for (int j = 1; j <= m; j++) {
                cur[j] = (a == nums2[j - 1]) ? prev[j - 1] + 1 : 0;
                best = Math.max(best, cur[j]);
            }
            int[] swap = prev;
            prev = cur;
            cur = swap;
        }
        return best;
    }
}
