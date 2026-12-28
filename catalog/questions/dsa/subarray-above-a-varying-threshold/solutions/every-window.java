class Solution {
    public int validSubarraySize(int[] nums, int threshold) {
        int best = -1;
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            int smallest = nums[i];
            for (int j = i; j < n; j++) {
                smallest = Math.min(smallest, nums[j]);
                int size = j - i + 1;
                long product = (long) smallest * size;
                if (product > threshold) {
                    best = Math.max(best, size);
                }
            }
        }
        return best;
    }
}
