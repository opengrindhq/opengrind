#include <vector>
using namespace std;

class Solution {
public:
    bool possibleToStamp(vector<vector<int>>& grid, int stampHeight, int stampWidth) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<int>> covered(m, vector<int>(n, 0));
        // Try every place a stamp can go, and mark its cells when none of them is occupied.
        for (int top = 0; top + stampHeight <= m; top++) {
            for (int left = 0; left + stampWidth <= n; left++) {
                int bottom = top + stampHeight, right = left + stampWidth;
                int taken = 0;
                for (int r = top; r < bottom; r++) {
                    for (int c = left; c < right; c++) taken += grid[r][c];
                }
                if (taken == 0) {
                    for (int r = top; r < bottom; r++) {
                        for (int c = left; c < right; c++) covered[r][c] = 1;
                    }
                }
            }
        }
        for (int row = 0; row < m; row++) {
            for (int col = 0; col < n; col++) {
                if (grid[row][col] == 0 && covered[row][col] == 0) return false;
            }
        }
        return true;
    }
};
