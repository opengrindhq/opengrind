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
                        fromStart[i][j] = (i > 0 && fromStart[i - 1][j]) || (j > 0 && fromStart[i][j - 1]);
                    }
                }
            }
        }
        if (!fromStart[m - 1][n - 1]) return true;
        // toEnd[i][j]: a route of 1s runs from cell (i, j) to the bottom-right corner.
        vector<vector<bool>> toEnd(m, vector<bool>(n, false));
        for (int i = m - 1; i >= 0; i--) {
            for (int j = n - 1; j >= 0; j--) {
                if (grid[i][j] == 1) {
                    if (i == m - 1 && j == n - 1) {
                        toEnd[i][j] = true;
                    } else {
                        toEnd[i][j] = (i < m - 1 && toEnd[i + 1][j]) || (j < n - 1 && toEnd[i][j + 1]);
                    }
                }
            }
        }
        // Every route takes exactly one cell from each diagonal i + j = d, so count the route cells on each diagonal.
        vector<int> count(m + n - 1, 0);
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (fromStart[i][j] && toEnd[i][j]) count[i + j]++;
            }
        }
        // A diagonal with one route cell holds the cut. The corners sit on the first and last diagonals, so skip those.
        for (int d = 1; d < m + n - 2; d++) {
            if (count[d] == 1) return true;
        }
        return false;
    }
};
