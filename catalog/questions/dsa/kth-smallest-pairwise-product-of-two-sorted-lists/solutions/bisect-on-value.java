class Solution {
    public long kthSmallestProduct(int[] nums1, int[] nums2, long k) {
        long lo = -10000000000L, hi = 10000000000L;
        while (lo < hi) {
            long mid = Math.floorDiv(lo + hi, 2L);
            if (countAtMost(nums1, nums2, mid) >= k) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }

    private long countAtMost(int[] nums1, int[] nums2, long v) {
        long total = 0;
        int m = nums2.length;
        for (int x : nums1) {
            if (x > 0) {
                total += countLessOrEqual(nums2, Math.floorDiv(v, (long) x));
            } else if (x < 0) {
                long t = -Math.floorDiv(-v, (long) x);
                total += m - countLessThan(nums2, t);
            } else if (v >= 0) {
                total += m;
            }
        }
        return total;
    }

    // How many elements of the sorted array are at most the value.
    private int countLessOrEqual(int[] a, long value) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] <= value) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    // How many elements of the sorted array are below the value.
    private int countLessThan(int[] a, long value) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] < value) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
