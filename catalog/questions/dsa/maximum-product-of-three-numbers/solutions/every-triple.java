class Solution {
    public int maximumProduct(int[] nums) {
        int n = nums.length;
        int best = Integer.MIN_VALUE;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    int product = nums[i] * nums[j] * nums[k];
                    best = Math.max(best, product);
                }
            }
        }
        return best;
    }
}
