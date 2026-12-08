class Solution {
    public int maxScoreAfterSplice(int[] nums1, int[] nums2) {
        long total1 = 0, total2 = 0;
        for (int i = 0; i < nums1.length; i++) {
            total1 += nums1[i];
            total2 += nums2[i];
        }
        long gain1 = 0, gain2 = 0, run1 = 0, run2 = 0;
        for (int i = 0; i < nums1.length; i++) {
            run1 = Math.max(0L, run1 + nums2[i] - nums1[i]);
            run2 = Math.max(0L, run2 + nums1[i] - nums2[i]);
            gain1 = Math.max(gain1, run1);
            gain2 = Math.max(gain2, run2);
        }
        return (int) Math.max(total1 + gain1, total2 + gain2);
    }
}
