#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestMagicSquare(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        for (int side = min(m, n); side >= 2; side--) {
            for (int top = 0; top + side <= m; top++) {
                for (int left = 0; left + side <= n; left++) {
                    vector<long long> rowTotals(side, 0), colTotals(side, 0), diagonals(2, 0);
                    for (int r = 0; r < side; r++) {
                        for (int c = 0; c < side; c++) {
                            int value = grid[top + r][left + c];
                            rowTotals[r] += value;
                            colTotals[c] += value;
                        }
                        diagonals[0] += grid[top + r][left + r];
                        diagonals[1] += grid[top + r][left + side - 1 - r];
                    }
                    long long target = rowTotals[0];
                    bool ok = diagonals[0] == target && diagonals[1] == target;
                    for (int t = 0; t < side; t++) {
                        ok = ok && rowTotals[t] == target && colTotals[t] == target;
                    }
                    if (ok) return side;
                }
            }
        }
        return 1;
    }
};
