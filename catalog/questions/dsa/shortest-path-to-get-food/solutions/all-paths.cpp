#include <vector>
using namespace std;

class Solution {
    vector<vector<bool>> seen;
    int m = 0, n = 0;
    int best = -1;

    void walk(const vector<vector<char>>& grid, int r, int c, int steps) {
        if (grid[r][c] == '#') {
            if (best == -1 || steps < best) best = steps;
            return;
        }
        seen[r][c] = true;
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        for (int k = 0; k < 4; k++) {
            int nr = r + dr[k], nc = c + dc[k];
            if (nr >= 0 && nr < m && nc >= 0 && nc < n && !seen[nr][nc] && grid[nr][nc] != 'X') {
                walk(grid, nr, nc, steps + 1);
            }
        }
        seen[r][c] = false;  // another route may need this cell
    }

public:
    int shortestPathToFood(vector<vector<char>>& grid) {
        m = grid.size();
        n = grid[0].size();
        best = -1;
        seen.assign(m, vector<bool>(n, false));
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == '*') walk(grid, r, c, 0);
            }
        }
        return best;
    }
};
