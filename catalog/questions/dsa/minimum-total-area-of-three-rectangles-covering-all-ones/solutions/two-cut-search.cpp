#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumSum(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<int>> rowp(rows, vector<int>(cols + 1, 0));
        vector<vector<int>> colp(cols, vector<int>(rows + 1, 0));
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++) rowp[r][c + 1] = rowp[r][c] + grid[r][c];
        for (int c = 0; c < cols; c++)
            for (int r = 0; r < rows; r++) colp[c][r + 1] = colp[c][r] + grid[r][c];

        // Area of the smallest rectangle holding every 1 in rows r1..r2-1 and columns c1..c2-1; 0 if none.
        auto box = [&](int r1, int r2, int c1, int c2) {
            int top = -1, bottom = -1, left = -1, right = -1;
            for (int r = r1; r < r2; r++) {
                if (rowp[r][c2] - rowp[r][c1] > 0) {
                    if (top < 0) top = r;
                    bottom = r;
                }
            }
            if (top < 0) return 0;
            for (int c = c1; c < c2; c++) {
                if (colp[c][r2] - colp[c][r1] > 0) {
                    if (left < 0) left = c;
                    right = c;
                }
            }
            return (bottom - top + 1) * (right - left + 1);
        };

        int best = 3 * rows * cols;
        for (int a = 1; a < rows; a++)
            for (int b = a + 1; b < rows; b++)
                best = min(best, box(0, a, 0, cols) + box(a, b, 0, cols) + box(b, rows, 0, cols));
        for (int a = 1; a < cols; a++)
            for (int b = a + 1; b < cols; b++)
                best = min(best, box(0, rows, 0, a) + box(0, rows, a, b) + box(0, rows, b, cols));
        for (int r = 1; r < rows; r++) {
            for (int c = 1; c < cols; c++) {
                best = min(best, box(0, r, 0, cols) + box(r, rows, 0, c) + box(r, rows, c, cols));
                best = min(best, box(r, rows, 0, cols) + box(0, r, 0, c) + box(0, r, c, cols));
                best = min(best, box(0, rows, 0, c) + box(0, r, c, cols) + box(r, rows, c, cols));
                best = min(best, box(0, rows, c, cols) + box(0, r, 0, c) + box(r, rows, 0, c));
            }
        }
        return best;
    }
};
