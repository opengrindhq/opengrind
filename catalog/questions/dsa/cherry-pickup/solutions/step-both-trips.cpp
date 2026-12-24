#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int cherryPickup(vector<vector<int>>& grid) {
        int n = grid.size();
        if (grid[0][0] == -1 || grid[n - 1][n - 1] == -1) return 0;
        const int NEG = -10000;
        // best[r1][r2]: most cherries so far with walker one in row r1 and walker two in row r2, after t moves each.
        vector<vector<int>> best(n, vector<int>(n, NEG));
        best[0][0] = grid[0][0];
        for (int t = 1; t <= 2 * n - 2; t++) {
            vector<vector<int>> before = best;
            best.assign(n, vector<int>(n, NEG));
            int lo = max(0, t - n + 1), hi = min(n - 1, t);
            for (int r1 = lo; r1 <= hi; r1++) {
                int c1 = t - r1;
                if (grid[r1][c1] == -1) continue;
                for (int r2 = r1; r2 <= hi; r2++) {
                    int c2 = t - r2;
                    if (grid[r2][c2] == -1) continue;
                    int prev = NEG;
                    for (int p1 : {r1, r1 - 1})
                        for (int p2 : {r2, r2 - 1})
                            if (p1 >= 0 && p2 >= 0) prev = max(prev, before[p1][p2]);
                    if (prev == NEG) continue;
                    // Both walkers on one cell pick its cherry once.
                    int gain = r1 == r2 ? grid[r1][c1] : grid[r1][c1] + grid[r2][c2];
                    int total = prev + gain;
                    best[r1][r2] = total;
                }
            }
        }
        return max(best[n - 1][n - 1], 0);
    }
};
