#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> shiftGrid(vector<vector<int>>& grid, int k) {
        int m = grid.size(), n = grid[0].size();
        for (int shift = 1; shift <= k; ++shift) {
            int last = grid[m - 1][n - 1];
            vector<vector<int>> moved(m, vector<int>(n));
            for (int i = 0; i < m; ++i) {
                for (int j = 0; j < n; ++j) {
                    if (j > 0) moved[i][j] = grid[i][j - 1];
                    else if (i > 0) moved[i][j] = grid[i - 1][n - 1];
                    else moved[i][j] = last;
                }
            }
            grid = moved;
        }
        return grid;
    }
};
