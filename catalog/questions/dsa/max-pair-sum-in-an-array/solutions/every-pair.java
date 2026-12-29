class Solution {
    public int maxSum(int[] nums) {
        int n = nums.length;
        int[] digits = new int[n];  // the largest digit of each number
        for (int i = 0; i < n; i++) {
            int digit = 0;
            for (int rest = nums[i]; rest > 0; rest /= 10) {
                digit = Math.max(digit, rest % 10);
            }
            digits[i] = digit;
        }
        int best = -1;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = nums[i] + nums[j];
                if (digits[i] == digits[j]) {
                    best = Math.max(best, total);
                }
            }
        }
        return best;
    }
}
