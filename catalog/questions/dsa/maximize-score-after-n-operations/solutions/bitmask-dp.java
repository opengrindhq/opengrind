class Solution {
    public int maxScore(int[] nums) {
        int size = nums.length;
        int full = (1 << size) - 1;
        // dp[mask] is the best score once the numbers in mask are removed, or -1 if no game reaches that mask.
        int[] dp = new int[1 << size];
        Arrays.fill(dp, -1);
        dp[0] = 0;
        for (int mask = 0; mask < full; mask++) {
            if (dp[mask] < 0) continue;
            int turn = Integer.bitCount(mask) / 2 + 1;
            for (int i = 0; i < size; i++) {
                if (((mask >> i) & 1) != 0) continue;
                for (int j = i + 1; j < size; j++) {
                    if (((mask >> j) & 1) != 0) continue;
                    int next = mask | (1 << i) | (1 << j);
                    int common = gcd(nums[i], nums[j]);
                    int gain = turn * common;
                    int score = dp[mask] + gain;
                    int kept = Math.max(dp[next], score);
                    dp[next] = kept;
                }
            }
        }
        return dp[full];
    }

    private int gcd(int a, int b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
