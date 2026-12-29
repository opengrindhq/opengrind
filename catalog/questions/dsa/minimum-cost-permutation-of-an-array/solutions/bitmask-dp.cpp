#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPermutation(vector<int>& nums) {
        int n = nums.size();
        int full = (1 << n) - 1;
        const int INF = 1000000000;
        // step[j][k]: what it costs to go from j to k.
        vector<vector<int>> step(n, vector<int>(n));
        for (int j = 0; j < n; j++) {
            for (int k = 0; k < n; k++) step[j][k] = abs(j - nums[k]);
        }
        // best[placed][j]: the cheapest way to finish the loop once the set `placed` is used and j was placed last.
        vector<vector<int>> best(1 << n, vector<int>(n, INF));
        for (int j = 0; j < n; j++) best[full][j] = step[j][0];
        // Every set holds 0, the start, so every set is an odd number.
        for (int placed = full - 2; placed > 0; placed -= 2) {
            for (int j = 0; j < n; j++) {
                if (!((placed >> j) & 1)) continue;
                int cheapest = INF;
                for (int k = 0; k < n; k++) {
                    if ((placed >> k) & 1) continue;
                    int cost = step[j][k] + best[placed | (1 << k)][k];
                    cheapest = min(cheapest, cost);
                }
                best[placed][j] = cheapest;
            }
        }
        // Walk from the start. The first k that keeps the cost is the smallest, so equal loops give the first in order.
        vector<int> perm = {0};
        int used = 1, cur = 0;
        while (used != full) {
            for (int k = 0; k < n; k++) {
                if (!((used >> k) & 1) && step[cur][k] + best[used | (1 << k)][k] == best[used][cur]) {
                    perm.push_back(k);
                    used |= 1 << k;
                    cur = k;
                    break;
                }
            }
        }
        return perm;
    }
};
