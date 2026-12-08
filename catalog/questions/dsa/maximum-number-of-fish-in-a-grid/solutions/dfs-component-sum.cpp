#include <vector>
#include <algorithm>

using namespace std;

class Solution {
public:
    int findMaxFish(vector<vector<int>>& grid) {
        int m = grid.size();
        int n = grid[0].size();
        vector<vector<bool>> visited(m, vector<bool>(n, false));

        auto dfs = [&](auto& self, int r, int c) -> int {
            if (r < 0 || r >= m || c < 0 || c >= n || grid[r][c] == 0 || visited[r][c]) {
                return 0;
            }
            visited[r][c] = true;
            int total = grid[r][c];
            int dirs[4][2] = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
            for (auto& d : dirs) {
                total += self(self, r + d[0], c + d[1]);
            }
            return total;
        };

        int best = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] > 0 && !visited[r][c]) {
                    best = max(best, dfs(dfs, r, c));
                }
            }
        }
        return best;
    }
};
