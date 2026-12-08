#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(vector<int>& houses, vector<vector<int>>& cost, int m, int n, int target) {
        const long long INF = 1000000000000000000LL;
        auto price = [&](int i, int colour) -> long long {
            if (houses[i] == 0) return cost[i][colour - 1];
            return houses[i] == colour ? 0 : INF;
        };
        // dp[c][k]: cheapest painting of the houses so far, the last one in colour c, with exactly k runs.
        vector<vector<long long>> dp(n + 1, vector<long long>(target + 1, INF));
        for (int c = 1; c <= n; c++) dp[c][1] = price(0, c);
        for (int i = 1; i < m; i++) {
            vector<vector<long long>> nxt(n + 1, vector<long long>(target + 1, INF));
            for (int k = 1; k <= target; k++) {
                int cheapest = 1;
                long long rival = INF;  // cheapest colour other than `cheapest`, ending k - 1 runs
                if (k > 1) {
                    for (int d = 1; d <= n; d++) {
                        if (dp[d][k - 1] < dp[cheapest][k - 1]) cheapest = d;
                    }
                    for (int d = 1; d <= n; d++) {
                        if (d != cheapest) rival = min(rival, dp[d][k - 1]);
                    }
                }
                for (int c = 1; c <= n; c++) {
                    long long p = price(i, c);
                    if (p >= INF) continue;
                    long long best = dp[c][k];
                    if (k > 1) best = min(best, c == cheapest ? rival : dp[cheapest][k - 1]);
                    if (best < INF) nxt[c][k] = p + best;
                }
            }
            dp = nxt;
        }
        long long answer = INF;
        for (int c = 1; c <= n; c++) answer = min(answer, dp[c][target]);
        return answer >= INF ? -1 : (int)answer;
    }
};
