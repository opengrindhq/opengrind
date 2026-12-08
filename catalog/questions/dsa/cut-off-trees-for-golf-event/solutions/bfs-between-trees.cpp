#include <algorithm>
#include <queue>
#include <vector>

using namespace std;

class Solution {
public:
    int cutOffTree(vector<vector<int>>& forest) {
        if (forest.empty() || forest[0].empty() || forest[0][0] == 0) return -1;

        int m = forest.size();
        int n = forest[0].size();
        vector<vector<int>> trees;
        for (int r = 0; r < m; ++r) {
            for (int c = 0; c < n; ++c) {
                if (forest[r][c] > 1) {
                    trees.push_back({forest[r][c], r, c});
                }
            }
        }
        sort(trees.begin(), trees.end());

        auto bfs = [&](int sr, int sc, int tr, int tc) -> int {
            if (sr == tr && sc == tc) return 0;
            queue<pair<int, int>> q;
            q.push({sr, sc});
            vector<vector<int>> dist(m, vector<int>(n, -1));
            dist[sr][sc] = 0;
            int dirs[4][2] = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};

            while (!q.empty()) {
                auto [r, c] = q.front();
                q.pop();
                int d = dist[r][c];
                for (int i = 0; i < 4; ++i) {
                    int nr = r + dirs[i][0];
                    int nc = c + dirs[i][1];
                    if (nr >= 0 && nr < m && nc >= 0 && nc < n && dist[nr][nc] == -1 && forest[nr][nc] != 0) {
                        if (nr == tr && nc == tc) return d + 1;
                        dist[nr][nc] = d + 1;
                        q.push({nr, nc});
                    }
                }
            }
            return -1;
        };

        int cr = 0, cc = 0;
        int total = 0;
        for (const auto& t : trees) {
            int d = bfs(cr, cc, t[1], t[2]);
            if (d == -1) return -1;
            total += d;
            cr = t[1];
            cc = t[2];
        }
        return total;
    }
};
