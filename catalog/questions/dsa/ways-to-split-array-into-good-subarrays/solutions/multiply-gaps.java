class Solution {
    public int numberOfGoodSubarraySplits(int[] nums) {
        final long MOD = 1_000_000_007L;
        long answer = 0;
        int lastOne = -1;
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] == 1) {
                answer = lastOne == -1 ? 1 : answer * (i - lastOne) % MOD;
                lastOne = i;
            }
        }
        return (int) answer;
    }
}
