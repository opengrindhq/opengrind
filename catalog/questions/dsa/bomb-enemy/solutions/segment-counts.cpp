#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEnemyKills(vector<vector<char>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<int>> rowKills(m, vector<int>(n, 0));
        vector<vector<int>> colKills(m, vector<int>(n, 0));
        // Each row: count a stretch from left up to right, the next wall or the edge.
        for (int r = 0; r < m; r++) {
            int j = 0;
            while (j < n) {
                if (grid[r][j] == 'W') { j++; continue; }
                int left = j, right = j, rowCount = 0;
                while (right < n && grid[r][right] != 'W') {
                    if (grid[r][right] == 'E') rowCount++;
                    right++;
                }
                for (int k = left; k < right; k++) rowKills[r][k] = rowCount;
                j = right;
            }
        }
        // Each column: count a stretch from top down to bottom, the next wall or the edge.
        for (int c = 0; c < n; c++) {
            int i = 0;
            while (i < m) {
                if (grid[i][c] == 'W') { i++; continue; }
                int top = i, bottom = i, colCount = 0;
                while (bottom < m && grid[bottom][c] != 'W') {
                    if (grid[bottom][c] == 'E') colCount++;
                    bottom++;
                }
                for (int k = top; k < bottom; k++) colKills[k][c] = colCount;
                i = bottom;
            }
        }
        int best = 0;
        for (int row = 0; row < m; row++) {
            for (int col = 0; col < n; col++) {
                if (grid[row][col] == '0') {
                    int kills = rowKills[row][col] + colKills[row][col];
                    best = max(best, kills);
                }
            }
        }
        return best;
    }
};
