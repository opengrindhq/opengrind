class Solution {
    public long largestBalancedSum(int[] nums) {
        int n = nums.length;
        long[] bestEndingAt = new long[n];
        for (int i = 0; i < n; i++) {
            long before = 0;
            for (int j = 0; j < i; j++) {
                long rise = (long) nums[i] - nums[j];
                int distance = i - j;
                if (rise >= distance && bestEndingAt[j] > before) before = bestEndingAt[j];
            }
            bestEndingAt[i] = nums[i] + before;
        }
        return Arrays.stream(bestEndingAt).max().getAsLong();
    }
}
