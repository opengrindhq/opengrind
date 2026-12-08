class Solution {
    public long maxRotateFunction(int[] nums) {
        int n = nums.length;
        long total = 0, value = 0;
        for (int i = 0; i < n; i++) {
            total += nums[i];
            value += (long) i * nums[i];
        }
        long best = value;
        // One rotation adds the total to the value, and takes back n times the element that moves to the front.
        for (int k = 1; k < n; k++) {
            value += total - (long) n * nums[n - k];
            best = Math.max(best, value);
        }
        return best;
    }
}
