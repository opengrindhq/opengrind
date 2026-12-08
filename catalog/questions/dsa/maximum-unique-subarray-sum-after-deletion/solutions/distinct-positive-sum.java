class Solution {
    public int maxSum(int[] nums) {
        int best = Integer.MIN_VALUE;
        for (int value : nums) {
            best = Math.max(best, value);
        }
        if (best <= 0) {
            return best;
        }
        boolean[] seen = new boolean[101];
        int sum = 0;
        for (int value : nums) {
            if (value > 0 && !seen[value]) {
                seen[value] = true;
                sum += value;
            }
        }
        return sum;
    }
}
