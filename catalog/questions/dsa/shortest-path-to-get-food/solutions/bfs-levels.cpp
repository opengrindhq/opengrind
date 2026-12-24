#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int shortestPathToFood(vector<vector<char>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<vector<int>> dist(m, vector<int>(n, -1));
        queue<pair<int, int>> queue;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == '*') {
                    dist[r][c] = 0;
                    queue.push({r, c});
                }
            }
        }
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        while (!queue.empty()) {
            auto [r, c] = queue.front();
            queue.pop();
            int steps = dist[r][c];
            if (grid[r][c] == '#') return steps;
            int nextSteps = steps + 1;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && dist[nr][nc] == -1 && grid[nr][nc] != 'X') {
                    dist[nr][nc] = nextSteps;
                    queue.push({nr, nc});
                }
            }
        }
        return -1;
    }
};
