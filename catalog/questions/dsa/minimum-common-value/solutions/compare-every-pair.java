class Solution {
    public int getCommon(int[] nums1, int[] nums2) {
        int best = -1;
        for (int a : nums1) {
            for (int b : nums2) {
                if (a == b && (best == -1 || a < best)) {
                    best = a;
                }
            }
        }
        return best;
    }
}
