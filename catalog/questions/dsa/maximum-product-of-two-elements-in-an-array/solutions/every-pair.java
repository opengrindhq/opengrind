class Solution {
    public int maxProduct(int[] nums) {
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                int a = nums[i] - 1;
                int b = nums[j] - 1;
                int product = a * b;
                best = Math.max(best, product);
            }
        }
        return best;
    }
}
