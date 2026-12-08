class Solution {
    public int minAbsoluteDifference(int[] nums, int x) {
        int n = nums.length;
        // A position never pairs with itself, so the gap is at least 1.
        int gap = Math.max(x, 1);
        long best = Long.MAX_VALUE;
        TreeMap<Integer, Integer> seen = new TreeMap<>();
        for (int i = gap; i < n; i++) {
            // nums[i - gap] is now far enough away to pair with nums[i].
            seen.merge(nums[i - gap], 1, Integer::sum);
            Integer below = seen.floorKey(nums[i]);
            if (below != null) best = Math.min(best, (long) nums[i] - below);
            Integer above = seen.ceilingKey(nums[i]);
            if (above != null) best = Math.min(best, (long) above - nums[i]);
        }
        return (int) best;
    }
}
