class Solution {
    public long countPairs(int[] nums, int k) {
        int n = nums.length;
        long total = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long product = (long) nums[i] * nums[j];
                long leftOver = product % k;
                if (leftOver == 0) total++;
            }
        }
        return total;
    }
}
