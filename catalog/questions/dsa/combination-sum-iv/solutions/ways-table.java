class Solution {
    public int combinationSum4(int[] nums, int target) {
        // ways[t] counts the sequences that add up to t. The empty sequence is the one way to make 0.
        long[] ways = new long[target + 1];
        ways[0] = 1;
        for (int total = 1; total <= target; total++) {
            long count = 0;
            for (int x : nums) {
                if (x <= total) count += ways[total - x]; // x goes first, the rest makes total - x
            }
            ways[total] = count;
        }
        return (int) ways[target];
    }
}
