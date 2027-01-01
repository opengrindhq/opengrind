#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumAmount(vector<vector<int>>& coins) {
        const int NEG = -1000000000;  // No route gets here with exactly this many tools used.
        int m = coins.size(), n = coins[0].size();
        // One entry for each column: the best totals with 0, 1 and 2 tools used.
        vector<array<int, 3>> prev(n, {NEG, NEG, NEG}), cur(n);
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int v = coins[i][j];
                array<int, 3> above = prev[j], left = {NEG, NEG, NEG}, arrive, best;
                if (j > 0) left = cur[j - 1];
                for (int k = 0; k < 3; k++) arrive[k] = max(above[k], left[k]);
                if (i == 0 && j == 0) arrive[0] = 0;
                for (int k = 0; k < 3; k++) {
                    // Take the cell's number, and the count stays the same.
                    int take = arrive[k] == NEG ? NEG : arrive[k] + v;
                    // Or stop the robber: the total stays the same, and the count goes up by one.
                    int stop = v < 0 && k > 0 ? arrive[k - 1] : NEG;
                    best[k] = max(take, stop);
                }
                cur[j] = best;
            }
            prev = cur;
        }
        return max({prev[n - 1][0], prev[n - 1][1], prev[n - 1][2]});
    }
};
