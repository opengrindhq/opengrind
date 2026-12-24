class Solution {
    public int combinationSum4(int[] nums, int target) {
        int total = count(nums, target);
        return total;
    }

    // The number of sequences that add up to `remaining`.
    private int count(int[] nums, int remaining) {
        if (remaining == 0) {
            int whole = 1; // nothing left to add: one whole sequence
            return whole;
        }
        int ways = 0;
        for (int x : nums) {
            if (x <= remaining) ways += count(nums, remaining - x); // x goes first, the rest makes what is left
        }
        return ways;
    }
}
