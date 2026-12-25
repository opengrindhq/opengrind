#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDotProduct(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size(), m = nums2.size();
        const long long none = -(1LL << 60);  // an empty beginning holds no pair, so it has no score
        // dp[i][j]: the best score using the first i values of nums1 and the first j of nums2.
        vector<vector<long long>> dp(n + 1, vector<long long>(m + 1, none));
        for (int i = 1; i <= n; i++) {
            long long x = nums1[i - 1];
            for (int j = 1; j <= m; j++) {
                long long y = nums2[j - 1];
                long long diag = dp[i - 1][j - 1], up = dp[i - 1][j], left = dp[i][j - 1];
                // Pair x with y. Add the best score before both, or nothing if that score is negative.
                long long product = x * y;
                long long before = max(0LL, diag);
                long long pair = product + before;
                // Or leave out x (up), or leave out y (left).
                dp[i][j] = max({up, left, pair});
            }
        }
        return (int)dp[n][m];
    }
};
