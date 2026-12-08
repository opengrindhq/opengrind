class Solution {
    public int combinationSum4(int[] nums, int target) {
        // ways[t] counts the sequences that add up to t.
        long[] ways = new long[target + 1];
        ways[0] = 1;
        for (int total = 1; total <= target; total++) {
            for (int x : nums) {
                if (x <= total) ways[total] += ways[total - x];
            }
        }
        return (int) ways[target];
    }
}
