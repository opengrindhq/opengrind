#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minimizeInconvenience(vector<vector<int>>& grid) {
        int n = grid.size();
        int best = largest(distances(grid));
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++)
                if (grid[r][c] == 0) {
                    grid[r][c] = 1;
                    best = min(best, largest(distances(grid)));
                    grid[r][c] = 0;
                }
        return best;
    }

private:
    vector<vector<int>> distances(const vector<vector<int>>& grid) {
        int n = grid.size();
        vector<vector<int>> dist(n, vector<int>(n, -1));
        queue<pair<int, int>> q;
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++)
                if (grid[r][c] == 1) {
                    dist[r][c] = 0;
                    q.push({r, c});
                }
        while (!q.empty()) {
            int r = q.front().first, c = q.front().second;
            q.pop();
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++) {
                    int nr = r + dr, nc = c + dc;
                    if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] < 0) {
                        dist[nr][nc] = dist[r][c] + 1;
                        q.push({nr, nc});
                    }
                }
        }
        return dist;
    }

    int largest(const vector<vector<int>>& dist) {
        int most = 0;
        for (const vector<int>& row : dist)
            for (int d : row) most = max(most, d);
        return most;
    }
};
