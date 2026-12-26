class Solution {
    public int longestSubarray(int[] nums) {
        int bestAnd = 0, bestLen = 0;
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            int acc = -1;  // all bits set, so the first AND keeps the first number
            for (int j = i; j < n; j++) {
                acc &= nums[j];
                if (acc > bestAnd) {
                    bestAnd = acc;
                    bestLen = j - i + 1;
                } else if (acc == bestAnd) {
                    bestLen = Math.max(bestLen, j - i + 1);
                }
            }
        }
        return bestLen;
    }
}
