#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minDistance(vector<int>& houses, int k) {
        vector<int> h = houses;
        sort(h.begin(), h.end());
        int n = h.size();
        vector<vector<long long>> cost(n, vector<long long>(n, 0));
        for (int l = 0; l < n; l++) {
            for (int r = l; r < n; r++) {
                int mid = h[(l + r) / 2];
                long long total = 0;
                for (int t = l; t <= r; t++) total += abs(h[t] - mid);
                cost[l][r] = total;
            }
        }
        const long long none = LLONG_MAX / 4;
        vector<vector<long long>> best(k + 1, vector<long long>(n + 1, none));
        best[0][0] = 0;
        for (int j = 1; j <= k; j++) {
            for (int i = j; i <= n; i++) {
                for (int start = j - 1; start < i; start++) {
                    best[j][i] = min(best[j][i], best[j - 1][start] + cost[start][i - 1]);
                }
            }
        }
        return (int)best[k][n];
    }
};
