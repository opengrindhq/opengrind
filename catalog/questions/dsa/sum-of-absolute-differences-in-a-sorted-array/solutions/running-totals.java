class Solution {
    public int[] getSumAbsoluteDifferences(int[] nums) {
        int n = nums.length;
        long total = 0;
        for (int x : nums) total += x;
        int[] result = new int[n];
        long leftSum = 0;
        for (int i = 0; i < n; i++) {
            long x = nums[i];
            long rightSum = total - leftSum - x;
            long value = (long) i * x - leftSum + rightSum - (long) (n - i - 1) * x;
            result[i] = (int) value;
            leftSum += x;
        }
        return result;
    }
}
