#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumObstacles(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        int cells = rows * cols;
        vector<int> cost(cells, INT_MAX);
        cost[0] = 0;
        vector<bool> done(cells, false);
        const int dr[] = {-1, 1, 0, 0};
        const int dc[] = {0, 0, -1, 1};
        for (int turn = 1; turn <= cells; turn++) {
            // Find the unfinished cell that is cheapest to reach, by looking at every cell.
            int best = INT_MAX, at = -1;
            for (int i = 0; i < cells; i++) {
                if (!done[i] && cost[i] < best) {
                    best = cost[i];
                    at = i;
                }
            }
            if (at == -1) break;
            done[at] = true;
            int r = at / cols, c = at % cols;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                int nxt = nr * cols + nc;
                if (!done[nxt] && best + grid[nr][nc] < cost[nxt]) cost[nxt] = best + grid[nr][nc];
            }
        }
        return cost[cells - 1];
    }
};
