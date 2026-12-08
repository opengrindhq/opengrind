class Solution {
    public int waysToSplitArray(int[] nums) {
        // Sums can reach about 10 billion, so they need a long.
        long total = 0;
        for (int x : nums) total += x;
        long prefix = 0;
        int count = 0;
        for (int i = 0; i < nums.length - 1; i++) {
            prefix += nums[i];
            if (2 * prefix >= total) count++;
        }
        return count;
    }
}
