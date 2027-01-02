class Solution {
    public int maxCircularSum(int[] nums) {
        int n = nums.length;
        long best = 0;
        for (long mask = 0; mask < (1L << n); mask++) {
            long total = 0;
            int touching = 0; // chosen neighbours around the circle: one run of two gives 1, a run of three gives 2 or more
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) {
                    total += nums[i];
                    if ((mask >> ((i + 1) % n) & 1) == 1) touching++;
                }
            }
            if (touching <= 1) best = Math.max(best, total);
        }
        return (int) best;
    }
}
