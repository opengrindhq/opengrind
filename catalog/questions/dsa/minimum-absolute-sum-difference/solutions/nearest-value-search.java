class Solution {
    public int minAbsoluteSumDiff(int[] nums1, int[] nums2) {
        final long MOD = 1_000_000_007L;
        int[] ordered = nums1.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        long total = 0;
        int bestSaving = 0;
        for (int i = 0; i < n; i++) {
            int value = nums1[i], target = nums2[i];
            int gap = Math.abs(value - target);
            total += gap;
            // Find the first value at or above the target. lo ends at n when there is none.
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (ordered[mid] >= target) hi = mid;
                else lo = mid + 1;
            }
            // A side with no value counts as endlessly far away.
            int belowGap = lo > 0 ? target - ordered[lo - 1] : Integer.MAX_VALUE;
            int aboveGap = lo < n ? ordered[lo] - target : Integer.MAX_VALUE;
            int nearest = Math.min(belowGap, aboveGap);
            int saving = gap - nearest;
            bestSaving = Math.max(bestSaving, saving);
        }
        // Take the saving off first: the remainder alone can be smaller than the saving.
        return (int) ((total - bestSaving) % MOD);
    }
}
