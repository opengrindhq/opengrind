#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<int> minCosts(vector<int>& cost, vector<int>& features) {
        int n = cost.size();
        const int INF = 1000000000;
        vector<vector<int>> dp(n + 1, vector<int>(4, INF));
        dp[0][0] = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i; j >= 0; j--) {
                for (int m = 0; m < 4; m++) {
                    if (dp[j][m] < INF) {
                        int nm = m | features[i];
                        dp[j + 1][nm] = min(dp[j + 1][nm], dp[j][m] + cost[i]);
                    }
                }
            }
        }
        vector<int> res;
        for (int k = 1; k <= n; k++) {
            res.push_back(dp[k][3] >= INF ? -1 : dp[k][3]);
        }
        return res;
    }
};
