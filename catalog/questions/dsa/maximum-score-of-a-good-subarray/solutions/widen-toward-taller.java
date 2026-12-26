class Solution {
    public int maximumScore(int[] nums, int k) {
        int n = nums.length;
        int left = k, right = k;
        long low = nums[k];
        long best = low;
        while (left > 0 || right < n - 1) {
            // A missing neighbour counts as smaller than any value, so the other side is taken.
            int leftValue = left > 0 ? nums[left - 1] : -1;
            int rightValue = right < n - 1 ? nums[right + 1] : -1;
            if (leftValue >= rightValue) {
                left--;
                low = Math.min(low, nums[left]);
            } else {
                right++;
                low = Math.min(low, nums[right]);
            }
            long width = right - left + 1;
            long score = low * width;
            best = Math.max(best, score);
        }
        return (int) best;
    }
}
