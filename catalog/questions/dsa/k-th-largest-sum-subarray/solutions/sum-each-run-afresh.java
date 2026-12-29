class Solution {
    public int kthLargestSubarraySum(int[] nums, int k) {
        int n = nums.length;
        int[] sums = new int[n * (n + 1) / 2];
        int count = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                // Forget the last sum and add this run from its first element.
                int size = end - start + 1;
                int total = 0;
                for (int offset = 0; offset < size; offset++) {
                    total += nums[start + offset];
                }
                sums[count++] = total;
            }
        }
        Arrays.sort(sums);
        int place = sums.length - k;
        return sums[place];
    }
}
