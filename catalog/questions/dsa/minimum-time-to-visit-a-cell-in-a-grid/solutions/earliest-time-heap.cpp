#include <climits>
#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTime(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        if (grid[0][1] > 1 && grid[1][0] > 1) return -1;
        vector<vector<int>> best(m, vector<int>(n, INT_MAX));
        best[0][0] = 0;
        priority_queue<tuple<int, int, int>, vector<tuple<int, int, int>>, greater<>> pq;
        pq.push({0, 0, 0});
        int dr[4] = {1, -1, 0, 0}, dc[4] = {0, 0, 1, -1};
        while (!pq.empty()) {
            auto [t, r, c] = pq.top();
            pq.pop();
            if (t > best[r][c]) continue;
            if (r == m - 1 && c == n - 1) return t;
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
                int arrive = t + 1, g = grid[nr][nc];
                if (g > arrive) arrive = ((g - arrive) % 2 == 0) ? g : g + 1;
                if (arrive < best[nr][nc]) {
                    best[nr][nc] = arrive;
                    pq.push({arrive, nr, nc});
                }
            }
        }
        return -1;
    }
};
