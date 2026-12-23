#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minPathSum(vector<vector<int>>& grid) {
        int rows = grid.size();
        int cols = grid[0].size();
        vector<int> best(cols, 0);
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (r == 0 && c == 0) {
                    best[c] = grid[0][0];
                } else if (r == 0) {
                    int left = best[c - 1];
                    best[c] = left + grid[r][c];
                } else if (c == 0) {
                    int above = best[c];
                    best[c] = above + grid[r][c];
                } else {
                    int above = best[c];  // not written in this row yet: still the row above's total
                    int left = best[c - 1];  // just written: this row's total
                    best[c] = min(above, left) + grid[r][c];
                }
            }
        }
        return best[cols - 1];
    }
};
