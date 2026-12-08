#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSum(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        int best = 0;  // every cell is at least 0, so no hourglass total is below 0
        for (int r = 0; r + 2 < m; r++) {
            for (int c = 0; c + 2 < n; c++) {
                int total = grid[r][c] + grid[r][c + 1] + grid[r][c + 2]
                          + grid[r + 1][c + 1]
                          + grid[r + 2][c] + grid[r + 2][c + 1] + grid[r + 2][c + 2];
                best = max(best, total);
            }
        }
        return best;
    }
};
