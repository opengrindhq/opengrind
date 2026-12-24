#include <algorithm>
#include <array>
#include <queue>
#include <vector>

class Solution {
public:
    int shortestPath(std::vector<std::vector<int>>& grid, int k) {
        int m = grid.size();
        int n = grid[0].size();
        // A route that only goes down and right has m + n - 3 cells between the corners. More removals never help.
        int limit = std::max(0, std::min(k, m + n - 3));
        int width = limit + 1;
        std::vector<char> seen((size_t)m * n * width, 0);
        const int dr[4] = {1, -1, 0, 0};
        const int dc[4] = {0, 0, 1, -1};
        std::queue<std::array<int, 4>> queue;  // row, column, removals used, steps
        seen[0] = 1;
        queue.push({0, 0, 0, 0});
        while (!queue.empty()) {
            std::array<int, 4> cur = queue.front();
            queue.pop();
            int r = cur[0], c = cur[1], used = cur[2], steps = cur[3];
            if (r == m - 1 && c == n - 1) return steps;
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
                int nu = used + grid[nr][nc];
                if (nu > limit) continue;
                size_t key = ((size_t)nr * n + nc) * width + nu;
                if (seen[key]) continue;
                seen[key] = 1;
                queue.push({nr, nc, nu, steps + 1});
            }
        }
        return -1;
    }
};
