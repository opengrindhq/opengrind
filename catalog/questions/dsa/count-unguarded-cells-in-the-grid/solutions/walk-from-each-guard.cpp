#include <vector>
using namespace std;

class Solution {
public:
    int countUnguarded(int m, int n, vector<vector<int>>& guards, vector<vector<int>>& walls) {
        // 0 empty, 1 guard, 2 wall, 3 empty cell seen by a guard
        vector<vector<int>> grid(m, vector<int>(n, 0));
        for (auto& w : walls) grid[w[0]][w[1]] = 2;
        for (auto& g : guards) grid[g[0]][g[1]] = 1;
        const int dr[4] = {1, -1, 0, 0};
        const int dc[4] = {0, 0, 1, -1};
        for (auto& g : guards) {
            for (int d = 0; d < 4; d++) {
                int r = g[0] + dr[d], c = g[1] + dc[d];
                while (r >= 0 && r < m && c >= 0 && c < n && grid[r][c] != 1 && grid[r][c] != 2) {
                    grid[r][c] = 3;
                    r += dr[d];
                    c += dc[d];
                }
            }
        }
        int count = 0;
        for (auto& row : grid)
            for (int v : row)
                if (v == 0) count++;
        return count;
    }
};
