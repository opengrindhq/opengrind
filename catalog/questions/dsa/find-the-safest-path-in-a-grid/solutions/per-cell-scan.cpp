#include <algorithm>
#include <climits>
#include <cstdlib>
#include <queue>
#include <tuple>
#include <utility>
#include <vector>

using namespace std;

class Solution {
public:
    int maximumSafenessFactor(vector<vector<int>>& grid) {
        int n = grid.size();
        vector<pair<int, int>> thieves;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    thieves.push_back({r, c});
                }
            }
        }

        vector<vector<int>> dist(n, vector<int>(n, 0));
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                int nearest = INT_MAX;
                for (auto& [tr, tc] : thieves) {
                    int gap = abs(r - tr) + abs(c - tc);
                    nearest = min(nearest, gap);
                }
                dist[r][c] = nearest;
            }
        }

        int dirs[4][2] = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        priority_queue<tuple<int, int, int>> pq;
        vector<vector<int>> maxSafe(n, vector<int>(n, -1));
        pq.push({dist[0][0], 0, 0});
        maxSafe[0][0] = dist[0][0];
        while (!pq.empty()) {
            auto [d, r, c] = pq.top();
            pq.pop();
            if (r == n - 1 && c == n - 1) {
                return d;
            }
            for (auto& dir : dirs) {
                int nr = r + dir[0];
                int nc = c + dir[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n) {
                    int nxt = min(d, dist[nr][nc]);
                    if (nxt > maxSafe[nr][nc]) {
                        maxSafe[nr][nc] = nxt;
                        pq.push({nxt, nr, nc});
                    }
                }
            }
        }
        return 0;
    }
};
