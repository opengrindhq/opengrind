class Solution {
    public int findLength(int[] nums1, int[] nums2) {
        int n = nums1.length, m = nums2.length;
        int best = 0;
        // prev[j]: the length of the shared run ending at value i - 1 of nums1 and value j of nums2, counted from 1.
        int[] prev = new int[m + 1];
        int[] cur = new int[m + 1];
        for (int i = 1; i <= n; i++) {
            int a = nums1[i - 1];
            for (int j = 1; j <= m; j++) {
                int b = nums2[j - 1];
                int before = prev[j - 1];  // the run ending one position earlier in both arrays
                if (a == b) {
                    cur[j] = before + 1;
                    best = Math.max(best, cur[j]);
                } else {
                    cur[j] = 0;  // no shared run ends at two different values
                }
            }
            int[] swap = prev;  // the old row is overwritten on the next pass
            prev = cur;
            cur = swap;
        }
        return best;
    }
}
