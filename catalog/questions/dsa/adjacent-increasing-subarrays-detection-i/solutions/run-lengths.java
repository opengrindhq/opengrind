class Solution {
    public boolean hasIncreasingSubarrays(int[] nums, int k) {
        int n = nums.length;
        int[] run = new int[n]; // length of the strictly increasing stretch that ends at each index
        for (int i = 0; i < n; i++) {
            run[i] = (i > 0 && nums[i] > nums[i - 1]) ? run[i - 1] + 1 : 1;
        }
        for (int a = 0; a + 2 * k <= n; a++) {
            if (run[a + k - 1] >= k && run[a + 2 * k - 1] >= k) {
                return true;
            }
        }
        return false;
    }
}
