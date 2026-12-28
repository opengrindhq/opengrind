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
                int value = grid[i - 1][j - 1];
                int aboveLeft = downRight[i - 1][j - 1];
                int aboveRight = downLeft[i - 1][j + 1];
                downRight[i][j] = value + aboveLeft;
                downLeft[i][j] = value + aboveRight;
            }
        }
        set<int> sums;
        // From here rows and columns count from 1, as in the padded arrays.
        for (int r = 1; r <= m; r++) {
            for (int c = 1; c <= n; c++) {
                sums.insert(grid[r - 1][c - 1]);
                for (int k = 1; r - k >= 1 && r + k <= m && c - k >= 1 && c + k <= n; k++) {
                    int top = r - k, bottom = r + k, left = c - k, right = c + k;
                    // Each side is named after the one corner it counts, so no corner is counted twice.
                    int topSide = downRight[r - 1][right - 1] - downRight[top - 1][c - 1];
                    int rightSide = downLeft[bottom - 1][c + 1] - downLeft[r - 1][right + 1];
                    int bottomSide = downRight[bottom][c] - downRight[r][left];
                    int leftSide = downLeft[r][left] - downLeft[top][c];
                    int total = topSide + rightSide + bottomSide + leftSide;
                    sums.insert(total);
                }
            }
        }
        vector<int> best;
        for (auto it = sums.rbegin(); it != sums.rend() && best.size() < 3; ++it) best.push_back(*it);
        return best;
    }
};
