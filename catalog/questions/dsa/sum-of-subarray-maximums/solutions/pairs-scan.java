class Solution {
    public long sumOfMaximums(int[] nums) {
        int n = nums.length;
        long total = 0;
        for (int start = 0; start < n; start++) {
            int largest = nums[start];
            for (int end = start; end < n; end++) {
                largest = Math.max(largest, nums[end]);
                total += largest;
            }
        }
        return total;
    }
}
