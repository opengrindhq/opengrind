#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int escapeTime(vector<vector<int>>& grid, int x, int y) {
        int n = grid.size(), m = grid[0].size();
        int never = n * m + 1;
        // The fire time of every cell: the second it catches fire, or never.
        vector<vector<int>> fire(n, vector<int>(m, never));
        queue<pair<int, int>> q;
        for (int r = 0; r < n; r++)
            for (int c = 0; c < m; c++)
                if (grid[r][c] == 0) {
                    fire[r][c] = 0;
                    q.push({r, c});
                }
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        while (!q.empty()) {
            pair<int, int> cur = q.front();
            q.pop();
            for (int k = 0; k < 4; k++) {
                int nr = cur.first + dr[k], nc = cur.second + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && fire[nr][nc] == never) {
                    fire[nr][nc] = fire[cur.first][cur.second] + 1;
                    q.push({nr, nc});
                }
            }
        }

        // The person's search: a cell is entered only when the arrival is before its fire time.
        vector<vector<int>> dist(n, vector<int>(m, -1));
        dist[x][y] = 0;
        queue<pair<int, int>> p;
        p.push({x, y});
        while (!p.empty()) {
            pair<int, int> cur = p.front();
            p.pop();
            int r = cur.first, c = cur.second;
            bool onEdge = r == 0 || r == n - 1 || c == 0 || c == m - 1;
            bool isCorner = (r == 0 || r == n - 1) && (c == 0 || c == m - 1);
            if (onEdge && !isCorner) return dist[r][c];
            int arrival = dist[r][c] + 1;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && dist[nr][nc] == -1 && arrival < fire[nr][nc]) {
                    dist[nr][nc] = arrival;
                    p.push({nr, nc});
                }
            }
        }
        return -1;
    }
};
