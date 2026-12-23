#include <vector>
using namespace std;

class Solution {
    vector<vector<bool>> used;
    int n = 0;
    int best = -1;

    void walk(const vector<vector<int>>& grid, int r, int c, int squares) {
        if (r == n - 1 && c == n - 1) {
            if (best == -1 || squares < best) best = squares;
            return;
        }
        used[r][c] = true;
        for (int dr = -1; dr <= 1; dr++) {
            for (int dc = -1; dc <= 1; dc++) {
                int nr = r + dr, nc = c + dc;
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && !used[nr][nc] && grid[nr][nc] == 0) {
                    walk(grid, nr, nc, squares + 1);
                }
            }
        }
        used[r][c] = false;
    }

public:
    int shortestPathBinaryMatrix(vector<vector<int>>& grid) {
        n = grid.size();
        if (grid[0][0] == 1 || grid[n - 1][n - 1] == 1) return -1;
        best = -1;
        used.assign(n, vector<bool>(n, false));
        walk(grid, 0, 0, 1);
        return best;
    }
};
