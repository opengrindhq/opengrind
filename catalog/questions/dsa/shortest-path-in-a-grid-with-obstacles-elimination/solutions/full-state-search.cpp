#include <array>
#include <queue>
#include <unordered_set>
#include <vector>

class Solution {
public:
    int shortestPath(std::vector<std::vector<int>>& grid, int k) {
        int m = grid.size();
        int n = grid[0].size();
        const int dr[4] = {1, -1, 0, 0};
        const int dc[4] = {0, 0, 1, -1};
        std::unordered_set<int> seen = {0};  // row, column and removals used, packed into one number
        std::queue<std::array<int, 4>> queue;  // row, column, removals used, steps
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
                if (nu > k) continue;
                int key = (nr * n + nc) * (k + 1) + nu;
                if (!seen.insert(key).second) continue;
                queue.push({nr, nc, nu, steps + 1});
            }
        }
        return -1;
    }
};
