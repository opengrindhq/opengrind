class Solution {
    public int kthLargestSubarraySum(int[] nums, int k) {
        int n = nums.length;
        int[] sums = new int[n * (n + 1) / 2];
        int count = 0;
        for (int start = 0; start < n; start++) {
            int total = 0;
            for (int end = start; end < n; end++) {
                total += nums[end];
                sums[count++] = total;
            }
        }
        Arrays.sort(sums);
        int place = sums.length - k;
        return sums[place];
    }
}
