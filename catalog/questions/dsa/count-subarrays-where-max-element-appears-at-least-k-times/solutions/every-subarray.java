class Solution {
    public long countSubarrays(int[] nums, int k) {
        int top = nums[0];
        for (int x : nums) top = Math.max(top, x);
        int n = nums.length;
        long total = 0;
        for (int start = 0; start < n; start++) {
            int copies = 0;
            int found = 0;
            for (int end = start; end < n; end++) {
                if (nums[end] == top) copies++;
                if (copies >= k) found++;
            }
            total += found;
        }
        return total;
    }
}
