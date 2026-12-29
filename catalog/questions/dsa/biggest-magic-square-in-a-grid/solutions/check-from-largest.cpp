#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestMagicSquare(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // rowSum[r][c]: total of row r before column c. colSum[r][c]: total of column c before row r.
        vector<vector<long long>> rowSum(m, vector<long long>(n + 1, 0));
        vector<vector<long long>> colSum(m + 1, vector<long long>(n, 0));
        // downRight[r][c]: total of the diagonal that runs down and right and ends at cell (r - 1, c - 1).
        // downLeft[r][c]: total of the diagonal that runs down and left and ends at cell (r - 1, c).
        vector<vector<long long>> downRight(m + 1, vector<long long>(n + 1, 0));
        vector<vector<long long>> downLeft(m + 1, vector<long long>(n + 1, 0));
        for (int r = 0; r < m; r++) {
            int below = r + 1;
            for (int c = 0; c < n; c++) {
                rowSum[r][c + 1] = rowSum[r][c] + grid[r][c];
                colSum[below][c] = colSum[r][c] + grid[r][c];
                downRight[below][c + 1] = downRight[r][c] + grid[r][c];
                downLeft[below][c] = downLeft[r][c + 1] + grid[r][c];
            }
        }

        for (int side = min(m, n); side >= 2; side--) {
            for (int top = 0; top + side <= m; top++) {
                for (int left = 0; left + side <= n; left++) {
                    int bottom = top + side, right = left + side;
                    long long target = rowSum[top][right] - rowSum[top][left];
                    long long mainTotal = downRight[bottom][right] - downRight[top][left];
                    long long otherTotal = downLeft[bottom][left] - downLeft[top][right];
                    bool ok = mainTotal == target && otherTotal == target;
                    for (int step = 0; ok && step < side; step++) {
                        int r = top + step, c = left + step;
                        long long rowTotal = rowSum[r][right] - rowSum[r][left];
                        long long colTotal = colSum[bottom][c] - colSum[top][c];
                        ok = rowTotal == target && colTotal == target;
                    }
                    if (ok) return side;
                }
            }
        }
        return 1;
    }
};
