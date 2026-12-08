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
        for (int r = n - 1; r >= 0; r--) {
            for (int c = n - 1; c >= 0; c--) {
                if (grid[r][c]) {
                    down[r][c] = (r < n - 1 ? down[r + 1][c] : 0) + 1;
                    right[r][c] = (c < n - 1 ? right[r][c + 1] : 0) + 1;
                }
            }
        }
        int best = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                best = max(best, min(min(up[r][c], down[r][c]), min(left[r][c], right[r][c])));
            }
        }
        return best;
    }
};
