class Solution {
    public long countFairPairs(int[] nums, int lower, int upper) {
        long total = 0;
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                long pairSum = (long) nums[i] + nums[j];
                if (lower <= pairSum && pairSum <= upper) {
                    total++;
                }
            }
        }
        return total;
    }
}
