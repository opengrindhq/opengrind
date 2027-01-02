#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubsequence(vector<int>& nums, int k) {
        int n = nums.size();
        // dp[i][j]: the longest subsequence that ends at position i and uses at most j switches.
        vector<vector<int>> dp(n, vector<int>(k + 1, 1));
        int answer = 0;
        for (int i = 0; i < n; i++) {
            for (int p = 0; p < i; p++) {
                for (int j = 0; j <= k; j++) {
                    int length;
                    if (nums[p] == nums[i]) {
                        length = dp[p][j] + 1;
                    } else if (j > 0) {
                        length = dp[p][j - 1] + 1;
                    } else {
                        continue;
                    }
                    dp[i][j] = max(dp[i][j], length);
                }
            }
            answer = max(answer, dp[i][k]);
        }
        return answer;
    }
};
