#include <algorithm>
#include <queue>
#include <utility>
#include <vector>

using namespace std;

class Solution {
public:
    int findMaxFish(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<bool>> visited(m, vector<bool>(n, false));
        const int dirs[4][2] = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        int best = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                bool fresh = grid[r][c] > 0 && !visited[r][c];  // water that no walk has reached yet
                if (!fresh) continue;
                visited[r][c] = true;
                queue<pair<int, int>> waiting;
                waiting.push({r, c});
                int total = 0;
                while (!waiting.empty()) {
                    auto [y, x] = waiting.front();
                    waiting.pop();
                    total += grid[y][x];
                    for (auto& d : dirs) {
                        int ny = y + d[0], nx = x + d[1];
                        if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid[ny][nx] > 0 && !visited[ny][nx]) {
                            visited[ny][nx] = true;
                            waiting.push({ny, nx});
                        }
                    }
                }
                best = max(best, total);
            }
        }
        return best;
    }
};
