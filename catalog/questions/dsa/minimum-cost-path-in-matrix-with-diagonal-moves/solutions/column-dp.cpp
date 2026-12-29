#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minPathCost(vector<vector<int>>& grid) {
        int n = grid.size(), m = grid[0].size();
        const int unreached = 1000000000;  // no path gets to this cell
        // best[r] is the cheapest cost of a path from the start to row r of the current column.
        vector<int> best(n, unreached);
        best[n - 1] = grid[n - 1][0];
        for (int c = 1; c < m; c++) {
            vector<int> before = best;  // the costs of the column before
            best.assign(n, unreached);
            for (int r = 0; r < n; r++) {
                int up = r - 1, down = r + 1;
                int cheapest = before[r];  // the cheapest way to a cell that can move into this one
                if (up >= 0) cheapest = min(cheapest, before[up]);
                if (down < n) cheapest = min(cheapest, before[down]);
                if (cheapest < unreached) best[r] = cheapest + grid[r][c];
            }
        }
        return best[n - 1];
    }
};
