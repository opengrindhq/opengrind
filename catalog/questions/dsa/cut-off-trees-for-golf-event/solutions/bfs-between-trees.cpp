#include <algorithm>
#include <queue>
#include <utility>
#include <vector>

class Solution {
public:
    int cutOffTree(std::vector<std::vector<int>>& forest) {
        if (forest[0][0] == 0) return -1;
        int m = forest.size();
        int n = forest[0].size();
        std::vector<std::vector<int>> trees;
        for (int r = 0; r < m; ++r) {
            for (int c = 0; c < n; ++c) {
                if (forest[r][c] > 1) trees.push_back({forest[r][c], r, c});
            }
        }
        std::sort(trees.begin(), trees.end());

        int total = 0;
        int cr = 0;
        int cc = 0;
        for (const auto& tree : trees) {
            int tr = tree[1];
            int tc = tree[2];
            std::vector<std::vector<int>> steps(m, std::vector<int>(n, -1));
            int leg = bfs(forest, steps, cr, cc, tr, tc);
            if (leg == -1) return -1;
            total += leg;
            cr = tr;
            cc = tc;
        }
        return total;
    }

private:
    int bfs(const std::vector<std::vector<int>>& forest, std::vector<std::vector<int>>& steps,
            int sr, int sc, int tr, int tc) {
        steps[sr][sc] = 0;
        if (sr == tr && sc == tc) return 0;
        int m = forest.size();
        int n = forest[0].size();
        const int dirs[4][2] = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        std::queue<std::pair<int, int>> queue;
        queue.push({sr, sc});
        while (!queue.empty()) {
            auto [r, c] = queue.front();
            queue.pop();
            for (const auto& dir : dirs) {
                int nr = r + dir[0];
                int nc = c + dir[1];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && forest[nr][nc] != 0 && steps[nr][nc] == -1) {
                    steps[nr][nc] = steps[r][c] + 1;
                    if (nr == tr && nc == tc) return steps[nr][nc];
                    queue.push({nr, nc});
                }
            }
        }
        return -1;
    }
};
