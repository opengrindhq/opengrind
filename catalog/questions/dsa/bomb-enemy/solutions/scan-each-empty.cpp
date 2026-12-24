#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEnemyKills(vector<vector<char>>& grid) {
        int m = grid.size(), n = grid[0].size();
        int best = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] != '0') continue;
                int kills = 0;
                int left = c, right = c;
                while (left > 0 && grid[r][left - 1] != 'W') {
                    left--;
                    if (grid[r][left] == 'E') kills++;
                }
                while (right < n - 1 && grid[r][right + 1] != 'W') {
                    right++;
                    if (grid[r][right] == 'E') kills++;
                }
                int top = r, bottom = r;
                while (top > 0 && grid[top - 1][c] != 'W') {
                    top--;
                    if (grid[top][c] == 'E') kills++;
                }
                while (bottom < m - 1 && grid[bottom + 1][c] != 'W') {
                    bottom++;
                    if (grid[bottom][c] == 'E') kills++;
                }
                best = max(best, kills);
            }
        }
        return best;
    }
};
