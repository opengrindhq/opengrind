class Solution {
    public int subarraySum(int[] nums) {
        int n = nums.length;
        int[] prefix = new int[n + 1];  // prefix[j] is the sum of the first j values
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        int total = 0;
        for (int i = 0; i < n; i++) {
            int start = Math.max(0, i - nums[i]);
            int windowSum = prefix[i + 1] - prefix[start];
            total += windowSum;
        }
        return total;
    }
}
