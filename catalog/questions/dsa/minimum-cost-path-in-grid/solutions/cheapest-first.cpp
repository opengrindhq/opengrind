#include <climits>
#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int minPathCost(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<int>> best(rows, vector<int>(cols, INT_MAX));
        priority_queue<tuple<int, int, int>, vector<tuple<int, int, int>>, greater<>> pq;
        best[0][0] = grid[0][0];
        pq.emplace(grid[0][0], 0, 0);
        int dr[] = {-1, 1, 0, 0}, dc[] = {0, 0, -1, 1};
        while (!pq.empty()) {
            auto [cost, r, c] = pq.top();
            pq.pop();
            if (r == rows - 1 && c == cols - 1) return cost;
            if (cost > best[r][c]) continue;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols) {
                    int total = cost + grid[nr][nc];
                    if (total < best[nr][nc]) {
                        best[nr][nc] = total;
                        pq.emplace(total, nr, nc);
                    }
                }
            }
        }
        return best[rows - 1][cols - 1];
    }
};
