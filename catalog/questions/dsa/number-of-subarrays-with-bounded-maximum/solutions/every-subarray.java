class Solution {
    public int numSubarrayBoundedMax(int[] nums, int left, int right) {
        int total = 0;
        for (int start = 0; start < nums.length; start++) {
            int largest = -1;
            for (int end = start; end < nums.length; end++) {
                largest = Math.max(largest, nums[end]);
                if (left <= largest && largest <= right) total++;
            }
        }
        return total;
    }
}
