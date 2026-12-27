#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minDistance(vector<int>& houses, int k) {
        vector<int> h = houses;
        sort(h.begin(), h.end());
        int n = h.size();
        // cost[l][r] is the total walk when houses l through r share one mailbox at their middle house.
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
        // best[j][i] is the least total walk for the first i houses using j mailboxes.
        vector<vector<long long>> best(k + 1, vector<long long>(n + 1, none));
        best[0][0] = 0;
        for (int j = 1; j <= k; j++) {
            for (int i = j; i <= n; i++) {
                for (int start = j - 1; start < i; start++) {
                    // The last block is houses start through i - 1. The houses before it use one mailbox fewer.
                    long long before = best[j - 1][start];
                    long long walk = cost[start][i - 1];
                    long long total = before + walk;
                    if (total < best[j][i]) best[j][i] = total;
                }
            }
        }
        return (int)best[k][n];
    }
};
