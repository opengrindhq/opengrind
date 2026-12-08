#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getBiggestThree(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // Padded by one row and one column on each side, so every lookup stays inside the arrays.
        vector<vector<int>> downRight(m + 2, vector<int>(n + 2, 0));
        vector<vector<int>> downLeft(m + 2, vector<int>(n + 2, 0));
        for (int i = 1; i <= m; i++) {
            for (int j = 1; j <= n; j++) {
                downRight[i][j] = grid[i - 1][j - 1] + downRight[i - 1][j - 1];
                downLeft[i][j] = grid[i - 1][j - 1] + downLeft[i - 1][j + 1];
            }
        }
        set<int> sums;
        for (int r = 1; r <= m; r++) {
            for (int c = 1; c <= n; c++) {
                sums.insert(grid[r - 1][c - 1]);
                for (int k = 1; r - k >= 1 && r + k <= m && c - k >= 1 && c + k <= n; k++) {
                    sums.insert(downRight[r - 1][c + k - 1] - downRight[r - k - 1][c - 1]
                                + downLeft[r + k - 1][c + 1] - downLeft[r - 1][c + k + 1]
                                + downRight[r + k][c] - downRight[r][c - k]
                                + downLeft[r][c - k] - downLeft[r - k][c]);
                }
            }
        }
        vector<int> top;
        for (auto it = sums.rbegin(); it != sums.rend() && top.size() < 3; ++it) top.push_back(*it);
        return top;
    }
};
