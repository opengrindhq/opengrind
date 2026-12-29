#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    static constexpr int unreached = 1000000000;  // no path from this cell gets to the end

    // The cheapest cost of a path from this cell to the bottom-right corner.
    int go(const vector<vector<int>>& grid, int r, int c) {
        int n = grid.size(), m = grid[0].size();
        int here = grid[r][c];
        if (c == m - 1) return r == n - 1 ? here : +unreached;
        int ahead = unreached;
        for (int nr = r - 1; nr <= r + 1; nr++) {
            if (nr >= 0 && nr < n) ahead = min(ahead, go(grid, nr, c + 1));
        }
        return ahead < unreached ? here + ahead : +unreached;
    }

public:
    int minPathCost(vector<vector<int>>& grid) {
        return go(grid, grid.size() - 1, 0);
    }
};
