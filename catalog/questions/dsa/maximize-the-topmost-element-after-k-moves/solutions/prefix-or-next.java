class Solution {
    public int maximumTop(int[] nums, int k) {
        int n = nums.length;
        if (k == 0) {
            return nums[0];
        }
        if (n == 1) {
            return k % 2 == 1 ? -1 : nums[0];
        }
        if (k > n) {
            int largest = nums[0];
            for (int v : nums) {
                largest = Math.max(largest, v);
            }
            return largest;
        }
        int best = -1;
        for (int i = 0; i < k - 1; i++) {
            best = Math.max(best, nums[i]);
        }
        if (k < n) {
            best = Math.max(best, nums[k]);
        }
        return best;
    }
}
