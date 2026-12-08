#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDotProduct(vector<int>& nums1, vector<int>& nums2) {
        int n = nums1.size(), m = nums2.size();
        const long long none = -(1LL << 60);
        vector<vector<long long>> dp(n + 1, vector<long long>(m + 1, none));
        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= m; j++) {
                long long pair = (long long)nums1[i - 1] * nums2[j - 1] + max(0LL, dp[i - 1][j - 1]);
                dp[i][j] = max({dp[i - 1][j], dp[i][j - 1], pair});
            }
        }
        return (int)dp[n][m];
    }
};
