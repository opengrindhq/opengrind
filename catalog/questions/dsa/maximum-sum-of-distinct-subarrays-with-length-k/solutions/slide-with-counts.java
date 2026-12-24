class Solution {
    public long maximumSubarraySum(int[] nums, int k) {
        // How many times each value appears in the window.
        Map<Integer, Integer> counts = new HashMap<>();
        long total = 0;
        long best = 0;
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            counts.merge(value, 1, Integer::sum);
            total += value;
            if (i >= k) {
                // The window is k long again once the value that falls out is removed.
                int leaving = nums[i - k];
                total -= leaving;
                if (counts.merge(leaving, -1, Integer::sum) == 0) counts.remove(leaving);
            }
            // The window is all different exactly when it holds k distinct values.
            if (counts.size() == k) best = Math.max(best, total);
        }
        return best;
    }
}
