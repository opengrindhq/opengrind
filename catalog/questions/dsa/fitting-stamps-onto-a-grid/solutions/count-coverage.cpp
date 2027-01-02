#include <vector>
using namespace std;

class Solution {
public:
    bool possibleToStamp(vector<vector<int>>& grid, int stampHeight, int stampWidth) {
        int m = grid.size(), n = grid[0].size();
        // occ[i][j] counts the occupied cells above row i and left of column j, so any rectangle needs four lookups.
        vector<vector<int>> occ(m + 1, vector<int>(n + 1, 0));
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int above = occ[i][j + 1], beside = occ[i + 1][j], both = occ[i][j];
                int total = grid[i][j] + above + beside - both;
                occ[i + 1][j + 1] = total;
            }
        }
        // A place the stamp fits writes four marks. Summed later, they add 1 inside the stamp and 0 outside it.
        vector<vector<int>> diff(m + 1, vector<int>(n + 1, 0));
        for (int top = 0; top + stampHeight <= m; top++) {
            for (int left = 0; left + stampWidth <= n; left++) {
                int bottom = top + stampHeight, right = left + stampWidth;
                int taken = occ[bottom][right] - occ[top][right] - occ[bottom][left] + occ[top][left];
                if (taken == 0) {
                    diff[top][left] += 1;
                    diff[top][right] -= 1;
                    diff[bottom][left] -= 1;
                    diff[bottom][right] += 1;
                }
            }
        }
        // cover[r + 1][c + 1] is how many stamps lie over cell (r, c): the sum of the marks above and left of it.
        vector<vector<int>> cover(m + 1, vector<int>(n + 1, 0));
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                int above = cover[r][c + 1], beside = cover[r + 1][c], both = cover[r][c];
                int count = diff[r][c] + above + beside - both;
                cover[r + 1][c + 1] = count;
                if (grid[r][c] == 0 && count == 0) return false;
            }
        }
        return true;
    }
};
