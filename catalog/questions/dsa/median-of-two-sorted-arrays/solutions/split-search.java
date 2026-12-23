class Solution {
    public double findMedianSortedArrays(int[] nums1, int[] nums2) {
        // Search the cut in the shorter list; the cut in the longer list follows from it.
        if (nums1.length > nums2.length) {
            int[] swap = nums1;
            nums1 = nums2;
            nums2 = swap;
        }
        int m = nums1.length, n = nums2.length;
        int half = (m + n + 1) / 2;
        int lo = 0, hi = m;
        while (true) {
            int i = (lo + hi) / 2;
            int j = half - i;
            double left1 = i > 0 ? nums1[i - 1] : Double.NEGATIVE_INFINITY;
            double right1 = i < m ? nums1[i] : Double.POSITIVE_INFINITY;
            double left2 = j > 0 ? nums2[j - 1] : Double.NEGATIVE_INFINITY;
            double right2 = j < n ? nums2[j] : Double.POSITIVE_INFINITY;
            if (left1 <= right2 && left2 <= right1) {
                double left_max = Math.max(left1, left2);
                if ((m + n) % 2 == 1) return left_max;
                double right_min = Math.min(right1, right2);
                return (left_max + right_min) / 2.0;
            }
            if (left1 > right2) hi = i - 1;
            else lo = i + 1;
        }
    }
}
