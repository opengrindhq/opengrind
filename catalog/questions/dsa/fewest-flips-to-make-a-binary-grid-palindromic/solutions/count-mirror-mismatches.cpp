#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minFlips(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        int row_flips = 0;
        for (int r = 0; r < m; r++) {
            for (int left = 0; left < n / 2; left++) {
                int right = n - 1 - left;
                if (grid[r][left] != grid[r][right]) row_flips++;  // one flip fixes this pair and touches no other
            }
        }
        int col_flips = 0;
        for (int c = 0; c < n; c++) {
            for (int top = 0; top < m / 2; top++) {
                int bottom = m - 1 - top;
                if (grid[top][c] != grid[bottom][c]) col_flips++;
            }
        }
        return min(row_flips, col_flips);
    }
};
