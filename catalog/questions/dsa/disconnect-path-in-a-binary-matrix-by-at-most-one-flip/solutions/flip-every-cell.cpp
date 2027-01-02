#include <vector>
using namespace std;

class Solution {
    // Every cell a route of 1s from the top-left corner can get to, row by row.
    vector<vector<bool>> reach(const vector<vector<int>>& grid, int m, int n) {
        vector<vector<bool>> seen(m, vector<bool>(n, false));
        seen[0][0] = true;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (grid[i][j] == 1 && ((i > 0 && seen[i - 1][j]) || (j > 0 && seen[i][j - 1]))) seen[i][j] = true;
            }
        }
        return seen;
    }

public:
    bool isPossibleToCutPath(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<bool>> reached = reach(grid, m, n);
        if (!reached[m - 1][n - 1]) return true;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if ((i == 0 && j == 0) || (i == m - 1 && j == n - 1)) continue;
                grid[i][j] ^= 1;
                reached = reach(grid, m, n);
                grid[i][j] ^= 1;
                if (!reached[m - 1][n - 1]) return true;
            }
        }
        return false;
    }
};
