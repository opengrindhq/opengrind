class Solution {
    public long minCost(int[] nums, int[] cost) {
        long best = -1;
        Set<Integer> targets = new HashSet<>();
        for (int value : nums) {
            targets.add(value);
        }
        long[] pieces = new long[nums.length];
        for (int target : targets) {
            // What each position pays: its price for every step it is away from the target.
            long total = 0;
            for (int i = 0; i < nums.length; i++) {
                pieces[i] = (long) cost[i] * Math.abs(nums[i] - target);
                total += pieces[i];
            }
            if (best < 0 || total < best) {
                best = total;
            }
        }
        return best;
    }
}
