#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostToReach(vector<vector<int>>& grid, int x, int y) {
        int rows = grid.size(), cols = grid[0].size();
        if (grid[0][0] == 0) return -1;
        const int INF = 1000000000;
        vector<vector<int>> dist(rows, vector<int>(cols, INF));
        int dr[4] = {0, 0, 1, -1};
        int dc[4] = {1, -1, 0, 0};
        dist[0][0] = 0;
        // Each entry is cost, row, column. The smallest cost is on top.
        priority_queue<vector<int>, vector<vector<int>>, greater<vector<int>>> heap;
        heap.push({0, 0, 0});
        while (!heap.empty()) {
            vector<int> top = heap.top();
            heap.pop();
            int d = top[0], r = top[1], c = top[2];
            if (d > dist[r][c]) continue;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 0) continue;
                int nd = d + (dr[k] != 0 ? 1 : 0);
                if (nd < dist[nr][nc]) {
                    dist[nr][nc] = nd;
                    heap.push({nd, nr, nc});
                }
            }
        }
        return dist[x][y] < INF ? dist[x][y] : -1;
    }
};
