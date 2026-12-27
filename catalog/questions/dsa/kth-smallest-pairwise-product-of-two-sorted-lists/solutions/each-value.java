class Solution {
    public long kthSmallestProduct(int[] nums1, int[] nums2, long k) {
        int m = nums2.length;
        // The smallest product always comes from two numbers at the ends of their lists.
        long first = nums1[0], last = nums1[nums1.length - 1];
        long value = Math.min(
            Math.min(first * nums2[0], first * nums2[m - 1]),
            Math.min(last * nums2[0], last * nums2[m - 1]));
        while (true) {
            long atMost = 0;
            for (int x : nums1) {
                if (x > 0) {
                    // x * y <= value exactly when y <= value / x, rounded down
                    atMost += countBelow(nums2, Math.floorDiv(value, (long) x) + 1);
                } else if (x < 0) {
                    // x * y <= value exactly when y >= value / x, rounded up
                    long limit = -Math.floorDiv(-value, (long) x);
                    atMost += m - countBelow(nums2, limit);
                } else if (value >= 0) {
                    atMost += m;
                }
            }
            if (atMost >= k) return value;
            value++;
        }
    }

    // How many numbers of the sorted array are below the limit.
    private int countBelow(int[] a, long limit) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] < limit) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
