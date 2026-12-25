class Solution {
    public int maxAscendingSum(int[] nums) {
        int best = nums[0], current = nums[0];
        for (int i = 1; i < nums.length; i++) {
            int before = nums[i - 1];
            int value = nums[i];
            current = value > before ? current + value : value;
            best = Math.max(best, current);
        }
        return best;
    }
}
