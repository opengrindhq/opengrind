class Solution {
    public int[] getSumAbsoluteDifferences(int[] nums) {
        int n = nums.length;
        long total = 0;
        for (int x : nums) total += x;
        long leftSum = 0; // everything before position i
        int[] result = new int[n];
        for (int i = 0; i < n; i++) {
            long x = nums[i];
            long rightSum = total - leftSum - x; // everything after position i
            long leftCount = i;
            long rightCount = n - i - 1;
            long leftBlock = leftCount * x;
            long rightBlock = rightCount * x;
            long leftPart = leftBlock - leftSum;    // no value before i is above x
            long rightPart = rightSum - rightBlock; // no value after i is below x
            result[i] = (int) (leftPart + rightPart);
            leftSum += x;
        }
        return result;
    }
}
