class Solution {
    public long numberOfPairs(int[] nums1, int[] nums2, int k) {
        long total = 0;
        for (int a : nums1) {
            for (int b : nums2) {
                // t is the target: the number that has to divide a.
                long t = (long) b * k;
                if (a % t == 0) total++;
            }
        }
        return total;
    }
}
