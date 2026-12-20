class Solution {
    public int missingNumber(int[] nums) {
        int result = nums.length; // n: the one number from 0 to n that is no index
        for (int i = 0; i < nums.length; i++) {
            int v = nums[i];
            result ^= i ^ v; // a number met twice cancels itself out
        }
        return result;
    }
}
