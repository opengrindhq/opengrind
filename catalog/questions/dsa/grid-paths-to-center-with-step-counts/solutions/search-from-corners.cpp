#include <vector>
using namespace std;

class Solution {
public:
    int countCenterPaths(vector<vector<int>>& grid) {
        int n = grid.size(), mid = n / 2;
        vector<vector<bool>> onPath(n, vector<bool>(n, false));
        int total = 0;
        int corners[4][2] = {{0, 0}, {0, n - 1}, {n - 1, 0}, {n - 1, n - 1}};
        for (auto& corner : corners) {
            total += ways(grid, onPath, corner[0], corner[1], mid);
        }
        return total;
    }

private:
    int ways(vector<vector<int>>& grid, vector<vector<bool>>& onPath, int r, int c, int mid) {
        int n = grid.size();
        if (r == mid && c == mid) return 1;
        onPath[r][c] = true;
        int total = 0, power = grid[r][c];
        int dirs[4][2] = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        for (auto& d : dirs) {
            int nr = r + d[0] * power, nc = c + d[1] * power;
            if (nr >= 0 && nr < n && nc >= 0 && nc < n && !onPath[nr][nc]) {
                total += ways(grid, onPath, nr, nc, mid);
            }
        }
        onPath[r][c] = false;
        return total;
    }
};
