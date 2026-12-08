#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int countWalks(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        int walkable = 0, sr = 0, sc = 0, fr = 0, fc = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] != -1) walkable++;
                if (grid[r][c] == 1) {
                    sr = r;
                    sc = c;
                } else if (grid[r][c] == 2) {
                    fr = r;
                    fc = c;
                }
            }
        }
        vector<vector<bool>> used(rows, vector<bool>(cols, false));
        const int dr[4] = {-1, 1, 0, 0};
        const int dc[4] = {0, 0, -1, 1};
        // visited counts the cells this walk has entered so far, the current one included.
        function<int(int, int, int)> walk = [&](int r, int c, int visited) -> int {
            if (r == fr && c == fc) return visited == walkable ? 1 : 0;
            int total = 0;
            used[r][c] = true;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] != -1 && !used[nr][nc]) {
                    total += walk(nr, nc, visited + 1);
                }
            }
            used[r][c] = false;
            return total;
        };
        return walk(sr, sc, 1);
    }
};
