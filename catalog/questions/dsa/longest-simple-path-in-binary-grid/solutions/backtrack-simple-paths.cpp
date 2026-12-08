#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSimplePath(vector<vector<int>>& grid, int sx, int sy, int dx, int dy) {
        int n = grid.size(), m = grid[0].size();
        if (grid[sx][sy] == 0 || grid[dx][dy] == 0) return -1;
        vector<vector<bool>> visited(n, vector<bool>(m, false));
        int best = -1;
        int ddx[4] = {-1, 1, 0, 0}, ddy[4] = {0, 0, -1, 1};
        function<void(int, int, int)> walk = [&](int x, int y, int steps) {
            if (x == dx && y == dy) {
                best = max(best, steps);
                return;
            }
            visited[x][y] = true;
            for (int k = 0; k < 4; k++) {
                int nx = x + ddx[k], ny = y + ddy[k];
                if (nx >= 0 && nx < n && ny >= 0 && ny < m && grid[nx][ny] == 1 && !visited[nx][ny])
                    walk(nx, ny, steps + 1);
            }
            visited[x][y] = false;
        };
        walk(sx, sy, 0);
        return best;
    }
};
