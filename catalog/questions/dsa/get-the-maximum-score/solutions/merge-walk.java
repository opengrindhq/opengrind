class Solution {
    public int maxSum(int[] nums1, int[] nums2) {
        final long MOD = 1000000007L;
        int i = 0, j = 0;
        long a = 0, b = 0;
        while (i < nums1.length || j < nums2.length) {
            if (j >= nums2.length || (i < nums1.length && nums1[i] < nums2[j])) {
                a += nums1[i++];
            } else if (i >= nums1.length || nums2[j] < nums1[i]) {
                b += nums2[j++];
            } else {
                long best = Math.max(a, b) + nums1[i];
                a = best;
                b = best;
                i++;
                j++;
            }
        }
        return (int) (Math.max(a, b) % MOD);
    }
}
