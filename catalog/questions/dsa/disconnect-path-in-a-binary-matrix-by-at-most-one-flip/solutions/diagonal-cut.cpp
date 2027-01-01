#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPossibleToCutPath(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // fromStart[i][j]: a route of 1s reaches cell (i, j) from the top-left corner.
        vector<vector<bool>> fromStart(m, vector<bool>(n, false));
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (grid[i][j] == 1) {
                    if (i == 0 && j == 0) {
                        fromStart[i][j] = true;
                    } else {
                        bool above = i > 0 && fromStart[i - 1][j];
                        bool left = j > 0 && fromStart[i][j - 1];
                        fromStart[i][j] = above || left;
                    }
                }
            }
        }
        if (!fromStart[m - 1][n - 1]) return true;
        // toEnd[row][col]: a route of 1s runs from cell (row, col) to the bottom-right corner.
        vector<vector<bool>> toEnd(m, vector<bool>(n, false));
        for (int row = m - 1; row >= 0; row--) {
            for (int col = n - 1; col >= 0; col--) {
                if (grid[row][col] == 1) {
                    if (row == m - 1 && col == n - 1) {
                        toEnd[row][col] = true;
                    } else {
                        bool below = row < m - 1 && toEnd[row + 1][col];
                        bool right = col < n - 1 && toEnd[row][col + 1];
                        toEnd[row][col] = below || right;
                    }
                }
            }
        }
        // Every route takes exactly one cell from each diagonal i + j = d, so gather the route cells of each diagonal.
        vector<vector<pair<int, int>>> routeCells(m + n - 1);
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (fromStart[i][j] && toEnd[i][j]) routeCells[i + j].push_back({i, j});
            }
        }
        // A diagonal with one route cell holds the cut. The corners sit on the first and last diagonals, so skip those.
        for (int d = 1; d < m + n - 2; d++) {
            int count = routeCells[d].size();
            if (count == 1) return true;
        }
        return false;
    }
};
