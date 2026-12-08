#include <deque>
#include <utility>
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
        deque<pair<int, int>> dq;
        dist[0][0] = 0;
        dq.push_back(make_pair(0, 0));
        while (!dq.empty()) {
            pair<int, int> cur = dq.front();
            dq.pop_front();
            int r = cur.first, c = cur.second;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 0) continue;
                int w = dr[k] != 0 ? 1 : 0;
                int nd = dist[r][c] + w;
                if (nd < dist[nr][nc]) {
                    dist[nr][nc] = nd;
                    if (w == 0) dq.push_front(make_pair(nr, nc));
                    else dq.push_back(make_pair(nr, nc));
                }
            }
        }
        return dist[x][y] < INF ? dist[x][y] : -1;
    }
};
