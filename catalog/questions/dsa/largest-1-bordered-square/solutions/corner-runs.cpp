#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largest1BorderedSquare(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        // Consecutive ones that end at each cell, coming from its left and from above.
        vector<vector<int>> left(rows, vector<int>(cols, 0)), up = left;
        // Consecutive ones that start at each cell, going right and going down, and the smaller of the two.
        vector<vector<int>> right = left, down = left, limit = left;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c]) {
                    left[r][c] = (c > 0 ? left[r][c - 1] : 0) + 1;
                    up[r][c] = (r > 0 ? up[r - 1][c] : 0) + 1;
                }
            }
        }
        for (int i = rows - 1; i >= 0; i--) {
            for (int j = cols - 1; j >= 0; j--) {
                if (grid[i][j]) {
                    right[i][j] = (j + 1 < cols ? right[i][j + 1] : 0) + 1;
                    down[i][j] = (i + 1 < rows ? down[i + 1][j] : 0) + 1;
                    limit[i][j] = min(right[i][j], down[i][j]);
                }
            }
        }
        int best = 0;  // side length of the largest bordered square found so far
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                int size = limit[row][col];
                while (size > best) {
                    int farRow = row + size - 1, farCol = col + size - 1;
                    int across = left[farRow][farCol], upward = up[farRow][farCol];
                    int reach = min(across, upward);
                    if (reach >= size) {
                        best = size;
                        break;
                    }
                    size--;
                }
            }
        }
        return best * best;
    }
};
