#include <algorithm>
#include <cstdlib>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    vector<pair<int, int>> burning;
    int never;

    // Nothing blocks the fire, so a cell's fire time is the number of steps to the nearest burning cell.
    int fireTime(int r, int c) {
        if (burning.empty()) return never;
        vector<int> away;
        for (auto& [br, bc] : burning) away.push_back(abs(r - br) + abs(c - bc));
        return *min_element(away.begin(), away.end());
    }

public:
    int escapeTime(vector<vector<int>>& grid, int x, int y) {
        int n = grid.size(), m = grid[0].size();
        never = n * m + 1;
        burning.clear();
        for (int r = 0; r < n; r++)
            for (int c = 0; c < m; c++)
                if (grid[r][c] == 0) burning.push_back({r, c});
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        vector<vector<int>> dist(n, vector<int>(m, -1));
        dist[x][y] = 0;
        queue<pair<int, int>> q;
        q.push({x, y});
        while (!q.empty()) {
            auto [r, c] = q.front();
            q.pop();
            bool onEdge = r == 0 || r == n - 1 || c == 0 || c == m - 1;
            bool isCorner = (r == 0 || r == n - 1) && (c == 0 || c == m - 1);
            if (onEdge && !isCorner) return dist[r][c];
            int arrival = dist[r][c] + 1;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && dist[nr][nc] == -1 && arrival < fireTime(nr, nc)) {
                    dist[nr][nc] = arrival;
                    q.push({nr, nc});
                }
            }
        }
        return -1;
    }
};
