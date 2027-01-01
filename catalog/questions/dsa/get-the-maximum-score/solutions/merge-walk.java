class Solution {
    public int maxSum(int[] nums1, int[] nums2) {
        final long MOD = 1000000007L;
        int i = 0, j = 0;
        long a = 0, b = 0;  // the best total of a path now on nums1, and on nums2
        while (i < nums1.length || j < nums2.length) {
            if (j >= nums2.length || (i < nums1.length && nums1[i] < nums2[j])) {
                int value = nums1[i];
                a += value;
                i++;
            } else if (i >= nums1.length || nums2[j] < nums1[i]) {
                int value = nums2[j];
                b += value;
                j++;
            } else {
                int value = nums1[i];
                long kept = Math.max(a, b);  // either list can be reached from here, so only the larger total matters
                a = kept + value;
                b = kept + value;
                i++;
                j++;
            }
        }
        return (int) (Math.max(a, b) % MOD);
    }
}
