class Solution {
    public long maxSum(int[] nums, int m, int k) {
        // counts holds how many times each value is in the window; its size is the number of distinct values.
        HashMap<Integer, Integer> counts = new HashMap<>();
        long window = 0, best = 0;
        for (int i = 0; i < nums.length; i++) {
            counts.merge(nums[i], 1, Integer::sum);
            window += nums[i];
            if (i >= k) {
                int y = nums[i - k];
                window -= y;
                if (counts.merge(y, -1, Integer::sum) == 0) counts.remove(y);
            }
            if (i >= k - 1 && counts.size() >= m) best = Math.max(best, window);
        }
        return best;
    }
}
