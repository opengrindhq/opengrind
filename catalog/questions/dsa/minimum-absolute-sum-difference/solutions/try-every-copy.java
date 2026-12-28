class Solution {
    public int minAbsoluteSumDiff(int[] nums1, int[] nums2) {
        final long MOD = 1_000_000_007L;
        long total = 0;
        int bestSaving = 0;
        for (int i = 0; i < nums1.length; i++) {
            int value = nums1[i], target = nums2[i];
            int gap = Math.abs(value - target);
            total += gap;
            // The value already here is one of the copies, so nearest never ends above gap.
            int nearest = Integer.MAX_VALUE;
            for (int copy : nums1) {
                int newGap = Math.abs(copy - target);
                nearest = Math.min(nearest, newGap);
            }
            int saving = gap - nearest;
            bestSaving = Math.max(bestSaving, saving);
        }
        return (int) ((total - bestSaving) % MOD);
    }
}
