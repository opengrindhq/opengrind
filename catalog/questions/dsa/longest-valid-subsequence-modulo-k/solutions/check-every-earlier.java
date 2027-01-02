import java.util.Arrays;

class Solution {
    public int maximumLength(int[] nums, int k) {
        int best = 1;
        int n = nums.length;
        for (int target = 0; target < k; target++) {
            // dp[i]: the longest valid subsequence with this target that ends at position i.
            int[] dp = new int[n];
            Arrays.fill(dp, 1);
            for (int i = 0; i < n; i++) {
                int length = 1; // the value alone
                for (int j = 0; j < i; j++) {
                    if ((nums[j] + nums[i]) % k == target && dp[j] + 1 > length) {
                        length = dp[j] + 1;
                    }
                }
                dp[i] = length;
            }
            for (int d : dp) best = Math.max(best, d);
        }
        return best;
    }
}
