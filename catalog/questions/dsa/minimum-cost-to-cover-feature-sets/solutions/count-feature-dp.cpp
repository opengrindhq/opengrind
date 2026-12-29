#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<int> minCosts(vector<int>& cost, vector<int>& features) {
        int n = cost.size();
        const int INF = 1000000000;
        // dp[j][m] is the cheapest total of j models whose masks combine to m.
        vector<vector<int>> dp(n + 1, vector<int>(4, INF));
        dp[0][0] = 0;
        for (int i = 0; i < n; i++) {
            int c = cost[i], f = features[i];
            // Going downward on j means model i is never counted twice.
            for (int j = i; j >= 0; j--) {
                for (int m = 0; m < 4; m++) {
                    int base = dp[j][m];
                    if (base < INF) {
                        int nm = m | f;
                        int old = dp[j + 1][nm];
                        int total = base + c;
                        int kept = min(old, total);
                        dp[j + 1][nm] = kept;
                    }
                }
            }
        }
        vector<int> result;
        for (int k = 1; k <= n; k++) {
            result.push_back(dp[k][3] < INF ? dp[k][3] : -1);
        }
        return result;
    }
};
