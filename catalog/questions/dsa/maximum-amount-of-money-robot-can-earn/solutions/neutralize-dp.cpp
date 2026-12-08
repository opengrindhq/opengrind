#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumAmount(vector<vector<int>>& coins) {
        const int NEG = -1000000000;
        int m = coins.size(), n = coins[0].size();
        vector<array<int, 3>> prev(n), cur(n);
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int v = coins[i][j];
                array<int, 3> best = {NEG, NEG, NEG};
                auto relax = [&](const array<int, 3>& src) {
                    for (int k = 0; k < 3; k++) {
                        if (src[k] == NEG) continue;
                        best[k] = max(best[k], src[k] + v);
                        if (v < 0 && k < 2) best[k + 1] = max(best[k + 1], src[k]);
                    }
                };
                if (i == 0 && j == 0) relax({0, NEG, NEG});
                if (i > 0) relax(prev[j]);
                if (j > 0) relax(cur[j - 1]);
                cur[j] = best;
            }
            prev = cur;
        }
        return max({prev[n - 1][0], prev[n - 1][1], prev[n - 1][2]});
    }
};
