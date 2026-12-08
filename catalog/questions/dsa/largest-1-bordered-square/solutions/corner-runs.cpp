#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largest1BorderedSquare(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<int>> left(rows, vector<int>(cols, 0));
        vector<vector<int>> up = left, right = left, down = left;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c]) {
                    left[r][c] = 1 + (c > 0 ? left[r][c - 1] : 0);
                    up[r][c] = 1 + (r > 0 ? up[r - 1][c] : 0);
                }
            }
        }
        for (int r = rows - 1; r >= 0; r--) {
            for (int c = cols - 1; c >= 0; c--) {
                if (grid[r][c]) {
                    right[r][c] = 1 + (c + 1 < cols ? right[r][c + 1] : 0);
                    down[r][c] = 1 + (r + 1 < rows ? down[r + 1][c] : 0);
                }
            }
        }
        int best = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int size = min(right[r][c], down[r][c]);
                while (size > best) {
                    int br = r + size - 1, bc = c + size - 1;
                    if (min(left[br][bc], up[br][bc]) >= size) {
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
