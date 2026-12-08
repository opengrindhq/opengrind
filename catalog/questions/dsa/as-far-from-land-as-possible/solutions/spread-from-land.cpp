#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<vector<int>>& grid) {
        int n = grid.size();
        vector<vector<int>> dist(n, vector<int>(n, -1));
        queue<pair<int, int>> frontier;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    dist[r][c] = 0;
                    frontier.push(make_pair(r, c));
                }
            }
        }
        if (frontier.empty() || (int)frontier.size() == n * n) return -1;
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        int farthest = 0;
        while (!frontier.empty()) {
            pair<int, int> cur = frontier.front();
            frontier.pop();
            for (int k = 0; k < 4; k++) {
                int nr = cur.first + dr[k], nc = cur.second + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] == -1) {
                    dist[nr][nc] = dist[cur.first][cur.second] + 1;
                    farthest = max(farthest, dist[nr][nc]);
                    frontier.push(make_pair(nr, nc));
                }
            }
        }
        return farthest;
    }
};
