class Solution {
    private int digitSum(int x) {
        int s = 0;
        for (int v = x; v > 0; v /= 10) s += v % 10;
        return s;
    }

    public int maximumSum(int[] nums) {
        int best = -1;
        int n = nums.length;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int leftSum = digitSum(nums[i]);
                int rightSum = digitSum(nums[j]);
                if (leftSum == rightSum) {
                    int total = nums[i] + nums[j];
                    best = Math.max(best, total);
                }
            }
        }
        return best;
    }
}
