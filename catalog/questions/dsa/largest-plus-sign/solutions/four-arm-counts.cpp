#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int orderOfLargestPlusSign(int n, vector<vector<int>>& mines) {
        vector<vector<int>> grid(n, vector<int>(n, 1));
        for (auto& mine : mines) {
            grid[mine[0]][mine[1]] = 0;
        }
        // Consecutive ones ending at each cell in each direction, the cell itself included.
        vector<vector<int>> up(n, vector<int>(n, 0)), left(n, vector<int>(n, 0));
        vector<vector<int>> down(n, vector<int>(n, 0)), right(n, vector<int>(n, 0));
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c]) {
                    up[r][c] = (r > 0 ? up[r - 1][c] : 0) + 1;
                    left[r][c] = (c > 0 ? left[r][c - 1] : 0) + 1;
                }
            }
        }
        for (int i = n - 1; i >= 0; i--) {
            for (int j = n - 1; j >= 0; j--) {
                if (grid[i][j]) {
                    down[i][j] = (i < n - 1 ? down[i + 1][j] : 0) + 1;
                    right[i][j] = (j < n - 1 ? right[i][j + 1] : 0) + 1;
                }
            }
        }
        // A plus sign is as big as its shortest arm lets it be.
        vector<vector<int>> order(n, vector<int>(n, 0));
        int best = 0;
        for (int row = 0; row < n; row++) {
            for (int col = 0; col < n; col++) {
                order[row][col] = min(min(up[row][col], down[row][col]), min(left[row][col], right[row][col]));
                best = max(best, order[row][col]);
            }
        }
        return best;
    }
};
