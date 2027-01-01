class Solution {
    public long countSubarrays(int[] nums, int k) {
        long total = 0;
        for (int start = 0; start < nums.length; start++) {
            int acc = nums[start];
            for (int end = start; end < nums.length; end++) {
                acc &= nums[end];
                if (acc == k) total++;
            }
        }
        return total;
    }
}
