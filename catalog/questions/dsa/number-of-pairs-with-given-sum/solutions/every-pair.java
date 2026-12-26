class Solution {
    public long countPairsWithSum(int[] nums, long target) {
        long count = 0;
        int n = nums.length;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int pairSum = nums[i] + nums[j];
                if (pairSum == target) {
                    count += 1;
                }
            }
        }
        return count;
    }
}
