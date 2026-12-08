#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestMagicSquare(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // rowSum[i][j]: total of row i before column j. colSum[i][j]: total of column j before row i.
        vector<vector<long long>> rowSum(m, vector<long long>(n + 1, 0));
        vector<vector<long long>> colSum(m + 1, vector<long long>(n, 0));
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                rowSum[i][j + 1] = rowSum[i][j] + grid[i][j];
                colSum[i + 1][j] = colSum[i][j] + grid[i][j];
            }
        }
        // downRight[i][j] and downLeft[i][j] total the diagonals that end just above and left of (i, j).
        vector<vector<long long>> downRight(m + 1, vector<long long>(n + 1, 0));
        vector<vector<long long>> downLeft(m + 1, vector<long long>(n + 1, 0));
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                downRight[i + 1][j + 1] = downRight[i][j] + grid[i][j];
            }
            for (int j = n - 1; j >= 0; j--) {
                downLeft[i + 1][j] = downLeft[i][j + 1] + grid[i][j];
            }
        }

        for (int k = min(m, n); k >= 2; k--) {
            for (int i = 0; i + k <= m; i++) {
                for (int j = 0; j + k <= n; j++) {
                    long long target = rowSum[i][j + k] - rowSum[i][j];
                    bool ok = true;
                    for (int t = 0; t < k && ok; t++) {
                        ok = rowSum[i + t][j + k] - rowSum[i + t][j] == target &&
                             colSum[i + k][j + t] - colSum[i][j + t] == target;
                    }
                    ok = ok && downRight[i + k][j + k] - downRight[i][j] == target;
                    ok = ok && downLeft[i + k][j] - downLeft[i][j + k] == target;
                    if (ok) return k;
                }
            }
        }
        return 1;
    }
};
