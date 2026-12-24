#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestBridge(vector<vector<int>>& grid) {
        int n = grid.size();
        int dr[4] = {1, -1, 0, 0};
        int dc[4] = {0, 0, 1, -1};
        int sr = -1, sc = -1;
        for (int r = 0; r < n && sr < 0; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    sr = r;
                    sc = c;
                    break;
                }
            }
        }
        // flips holds the water cells changed to reach a cell, or -1 before it is reached.
        vector<vector<int>> flips(n, vector<int>(n, -1));
        flips[sr][sc] = 0;
        vector<pair<int, int>> queue = {{sr, sc}};
        // Collect the first island: every one of its cells joins the queue at 0.
        vector<pair<int, int>> stack = {{sr, sc}};
        while (!stack.empty()) {
            auto [r, c] = stack.back();
            stack.pop_back();
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && grid[nr][nc] == 1 && flips[nr][nc] < 0) {
                    flips[nr][nc] = 0;
                    queue.push_back({nr, nc});
                    stack.push_back({nr, nc});
                }
            }
        }
        // Grow outward from the whole island at once. Each water cell entered costs one flip.
        size_t head = 0;
        while (head < queue.size()) {
            auto [r, c] = queue[head];
            head++;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= n || nc < 0 || nc >= n || flips[nr][nc] >= 0) continue;
                if (grid[nr][nc] == 1) return flips[r][c];
                flips[nr][nc] = flips[r][c] + 1;
                queue.push_back({nr, nc});
            }
        }
        return -1;
    }
};
