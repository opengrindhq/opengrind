class Solution {
    public long minOperations(int[] nums1, int[] nums2, int k) {
        if (k == 0) {
            for (int i = 0; i < nums1.length; i++) {
                if (nums1[i] != nums2[i]) return -1;
            }
            return 0;
        }
        long positive = 0, net = 0;
        for (int i = 0; i < nums1.length; i++) {
            long d = (long) nums1[i] - nums2[i];
            if (d % k != 0) return -1;
            net += d;
            if (d > 0) positive += d;
        }
        return net != 0 ? -1 : positive / k;
    }
}
