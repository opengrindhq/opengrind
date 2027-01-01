class Solution {
    public long maxSum(int[] nums, int m, int k) {
        long best = 0;
        for (int start = 0; start < nums.length - k + 1; start++) {
            // Rebuild the window from scratch: its different values and its sum.
            HashSet<Integer> seen = new HashSet<>();
            long total = 0;
            for (int i = start; i < start + k; i++) {
                seen.add(nums[i]);
                total += nums[i];
            }
            if (seen.size() >= m) best = Math.max(best, total);
        }
        return best;
    }
}
