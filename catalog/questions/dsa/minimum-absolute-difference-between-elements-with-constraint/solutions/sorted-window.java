class Solution {
    public int minAbsoluteDifference(int[] nums, int x) {
        int n = nums.length;
        // A position never pairs with itself, so the gap is at least 1.
        int gap = Math.max(x, 1);
        long best = Long.MAX_VALUE;
        TreeMap<Integer, Integer> seen = new TreeMap<>();
        for (int i = gap; i < n; i++) {
            int ready = i - gap; // this position is now far enough away to pair with i
            seen.merge(nums[ready], 1, Integer::sum);
            int value = nums[i];
            Integer below = seen.floorKey(value);
            if (below != null) {
                long down = (long) value - below;
                best = Math.min(best, down);
            }
            Integer above = seen.ceilingKey(value);
            if (above != null) {
                long up = (long) above - value;
                best = Math.min(best, up);
            }
        }
        return (int) best;
    }
}
