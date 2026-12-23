class Solution {
    public int numSubarrayProductLessThanK(int[] nums, int k) {
        int count = 0;
        for (int start = 0; start < nums.length; start++) {
            long product = 1;
            int added = 0;
            for (int end = start; end < nums.length; end++) {
                product *= nums[end];
                if (product >= k) break;
                added++;
            }
            count += added;
        }
        return count;
    }
}
