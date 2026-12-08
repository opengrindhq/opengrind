#include <array>
#include <queue>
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
        // Collect the first island; every one of its cells starts the search at distance zero.
        vector<vector<bool>> seen(n, vector<bool>(n, false));
        vector<array<int, 2>> stack;
        stack.push_back({sr, sc});
        seen[sr][sc] = true;
        queue<array<int, 3>> front;
        while (!stack.empty()) {
            array<int, 2> cur = stack.back();
            stack.pop_back();
            front.push({cur[0], cur[1], 0});
            for (int k = 0; k < 4; k++) {
                int nr = cur[0] + dr[k], nc = cur[1] + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && !seen[nr][nc] && grid[nr][nc] == 1) {
                    seen[nr][nc] = true;
                    stack.push_back({nr, nc});
                }
            }
        }
        while (!front.empty()) {
            array<int, 3> cur = front.front();
            front.pop();
            for (int k = 0; k < 4; k++) {
                int nr = cur[0] + dr[k], nc = cur[1] + dc[k];
                if (nr < 0 || nr >= n || nc < 0 || nc >= n || seen[nr][nc]) continue;
                if (grid[nr][nc] == 1) return cur[2];
                seen[nr][nc] = true;
                front.push({nr, nc, cur[2] + 1});
            }
        }
        return -1;
    }
};
