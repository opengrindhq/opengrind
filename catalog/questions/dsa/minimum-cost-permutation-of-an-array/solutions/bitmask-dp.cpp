#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPermutation(vector<int>& nums) {
        int n = nums.size();
        int full = (1 << n) - 1;
        const int INF = 1000000000;
        // best[placed][j]: the cheapest cost to finish the loop when the set `placed` is used and j was placed last.
        vector<vector<int>> best(1 << n, vector<int>(n, INF));
        for (int j = 0; j < n; j++) best[full][j] = abs(j - nums[0]);
        for (int placed = full - 1; placed > 0; placed--) {
            if (!(placed & 1)) continue;
            for (int j = 0; j < n; j++) {
                if (!((placed >> j) & 1)) continue;
                for (int k = 0; k < n; k++) {
                    if ((placed >> k) & 1) continue;
                    int cost = abs(j - nums[k]) + best[placed | (1 << k)][k];
                    if (cost < best[placed][j]) best[placed][j] = cost;
                }
            }
        }
        vector<int> perm = {0};
        int placed = 1, cur = 0;
        while (placed != full) {
            for (int k = 0; k < n; k++) {
                if (!((placed >> k) & 1) && abs(cur - nums[k]) + best[placed | (1 << k)][k] == best[placed][cur]) {
                    perm.push_back(k);
                    placed |= 1 << k;
                    cur = k;
                    break;
                }
            }
        }
        return perm;
    }
};
