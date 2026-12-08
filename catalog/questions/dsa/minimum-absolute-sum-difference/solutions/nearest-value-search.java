class Solution {
    public int minAbsoluteSumDiff(int[] nums1, int[] nums2) {
        final long MOD = 1_000_000_007L;
        int n = nums1.length;
        int[] ordered = nums1.clone();
        Arrays.sort(ordered);
        long total = 0, bestDrop = 0;
        for (int i = 0; i < n; i++) {
            long gap = Math.abs((long) nums1[i] - nums2[i]);
            total += gap;
            int target = nums2[i];
            int at = lowerBound(ordered, target);
            long nearest = gap;
            if (at < n) nearest = Math.min(nearest, Math.abs((long) ordered[at] - target));
            if (at > 0) nearest = Math.min(nearest, Math.abs((long) ordered[at - 1] - target));
            bestDrop = Math.max(bestDrop, gap - nearest);
        }
        return (int) ((total - bestDrop) % MOD);
    }

    private int lowerBound(int[] arr, int target) {
        int lo = 0, hi = arr.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (arr[mid] < target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
