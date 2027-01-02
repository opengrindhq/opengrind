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
        int landings[4][2] = {{r + power, c}, {r - power, c}, {r, c + power}, {r, c - power}};
        for (auto& landing : landings) {
            int nr = landing[0], nc = landing[1];
            if (nr >= 0 && nr < n && nc >= 0 && nc < n && !onPath[nr][nc]) {
                total += ways(grid, onPath, nr, nc, mid);
            }
        }
        onPath[r][c] = false;
        return total;
    }
};
