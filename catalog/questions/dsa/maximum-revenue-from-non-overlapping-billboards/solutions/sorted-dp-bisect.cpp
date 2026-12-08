#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxRevenue(int m, vector<int>& billboards, vector<int>& revenue, int x) {
        int n = billboards.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return billboards[a] < billboards[b]; });
        vector<int> pos(n);
        vector<long long> rev(n);
        for (int i = 0; i < n; i++) {
            pos[i] = billboards[order[i]];
            rev[i] = revenue[order[i]];
        }
        vector<long long> dp(n + 1, 0);
        for (int i = 0; i < n; i++) {
            int k = upper_bound(pos.begin(), pos.end(), pos[i] - x) - pos.begin();
            dp[i + 1] = max(dp[i], rev[i] + dp[k]);
        }
        return dp[n];
    }
};
