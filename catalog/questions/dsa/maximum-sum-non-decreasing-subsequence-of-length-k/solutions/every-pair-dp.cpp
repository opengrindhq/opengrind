#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumOfLengthK(vector<int>& nums, int k) {
        int n = nums.size();
        const int NONE = INT_MIN;
        // dp[i][l] is the best sum of a non-decreasing run of length l that ends at index i.
        vector<vector<int>> dp(n, vector<int>(k + 1, NONE));
        int best = NONE;
        for (int i = 0; i < n; i++) {
            dp[i][1] = nums[i];
            for (int j = 0; j < i; j++) {
                if (nums[j] <= nums[i]) {
                    for (int l = 2; l <= k; l++) {
                        if (dp[j][l - 1] != NONE) {
                            int cand = dp[j][l - 1] + nums[i];
                            dp[i][l] = max(dp[i][l], cand);
                        }
                    }
                }
            }
            best = max(best, dp[i][k]);
        }
        return best == NONE ? -1 : best;
    }
};
