class Solution {
    public int maximumScore(int[] nums, int[] multipliers) {
        return best(nums, multipliers, 0, 0, nums.length - 1);
    }

    // The most that turns t, t + 1, ... can add when nums[lo..hi] is what is left.
    private int best(int[] nums, int[] multipliers, int t, int lo, int hi) {
        if (t == multipliers.length) return 0;
        int frontGain = multipliers[t] * nums[lo];
        int frontRest = best(nums, multipliers, t + 1, lo + 1, hi);
        int frontTotal = frontGain + frontRest;
        int backGain = multipliers[t] * nums[hi];
        int backRest = best(nums, multipliers, t + 1, lo, hi - 1);
        int backTotal = backGain + backRest;
        int total = Math.max(frontTotal, backTotal);
        return total;
    }
}
