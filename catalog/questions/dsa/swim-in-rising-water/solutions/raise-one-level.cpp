#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int swimInWater(vector<vector<int>>& grid) {
        int n = grid.size();
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        for (int t = 0; t < n * n; t++) {
            if (grid[0][0] > t) {
                continue;
            }
            vector<vector<bool>> seen(n, vector<bool>(n, false));
            seen[0][0] = true;
            queue<pair<int, int>> queue;
            queue.push({0, 0});
            while (!queue.empty()) {
                auto [r, c] = queue.front();
                queue.pop();
                if (r == n - 1 && c == n - 1) {
                    return t;
                }
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr >= 0 && nr < n && nc >= 0 && nc < n && !seen[nr][nc] && grid[nr][nc] <= t) {
                        seen[nr][nc] = true;
                        queue.push({nr, nc});
                    }
                }
            }
        }
        return -1;
    }
};
