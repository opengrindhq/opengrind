class Solution {
    public boolean hasIncreasingSubarrays(int[] nums, int k) {
        int n = nums.length;
        int[] stretch = new int[n]; // how many values the rising stretch ending at each index holds
        for (int i = 0; i < n; i++) {
            stretch[i] = (i > 0 && nums[i] > nums[i - 1]) ? stretch[i - 1] + 1 : 1;
        }
        for (int a = 0; a + 2 * k <= n; a++) {
            int first = stretch[a + k - 1];
            int second = stretch[a + 2 * k - 1];
            if (first >= k && second >= k) {
                return true;
            }
        }
        return false;
    }
}
