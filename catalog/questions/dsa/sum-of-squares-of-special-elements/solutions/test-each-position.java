class Solution {
    public int sumOfSquares(int[] nums) {
        int n = nums.length;
        int total = 0;
        for (int position = 1; position <= n; position++) {
            if (n % position == 0) total += nums[position - 1] * nums[position - 1];
        }
        return total;
    }
}
