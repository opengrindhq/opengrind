class Solution {
    public double maxAverage(int[] nums, int k) {
        int n = nums.length;
        int lo0 = Integer.MAX_VALUE, hi0 = Integer.MIN_VALUE;
        for (int x : nums) {
            lo0 = Math.min(lo0, x);
            hi0 = Math.max(hi0, x);
        }
        double lo = lo0, hi = hi0;
        for (int iter = 0; iter < 60; iter++) {
            double mid = (lo + hi) / 2;
            if (reaches(nums, k, mid)) {
                lo = mid;
            } else {
                hi = mid;
            }
        }
        return lo;
    }

    // Shift every entry down by the guess. A run of at least k entries whose average reaches the guess
    // has a sum of at least zero after the shift.
    private boolean reaches(int[] nums, int k, double guess) {
        int n = nums.length;
        double[] prefix = new double[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i] - guess;
        double lowest = Double.POSITIVE_INFINITY;
        for (int i = k; i <= n; i++) {
            lowest = Math.min(lowest, prefix[i - k]);
            double total = prefix[i] - lowest;
            if (total >= 0) return true;
        }
        return false;
    }
}
