#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<vector<int>>& grid) {
        int n = grid.size();
        vector<vector<int>> dist(n, vector<int>(n, -1));
        vector<pair<int, int>> queue;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    dist[r][c] = 0;
                    queue.push_back({r, c});
                }
            }
        }
        if (queue.empty() || (int)queue.size() == n * n) return -1;
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        int farthest = 0;
        size_t head = 0;  // the front of the queue
        while (head < queue.size()) {
            auto [r, c] = queue[head];
            head++;
            int distance = dist[r][c] + 1;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] == -1) {
                    dist[nr][nc] = distance;
                    farthest = max(farthest, distance);
                    queue.push_back({nr, nc});
                }
            }
        }
        return farthest;
    }
};
