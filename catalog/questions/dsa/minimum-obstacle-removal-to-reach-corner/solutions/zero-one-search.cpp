#include <array>
#include <climits>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumObstacles(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<int>> cost(rows, vector<int>(cols, INT_MAX));
        cost[0][0] = 0;
        deque<array<int, 3>> queue;  // walls knocked down so far, row, column
        queue.push_back({0, 0, 0});
        const int dr[] = {-1, 1, 0, 0};
        const int dc[] = {0, 0, -1, 1};
        while (!queue.empty()) {
            auto [walls, r, c] = queue.front();
            queue.pop_front();
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                int step = grid[nr][nc];
                if (walls + step < cost[nr][nc]) {
                    cost[nr][nc] = walls + step;
                    // Open ground costs nothing, so it goes to the front; a wall costs one, so it waits at the back.
                    if (step == 0) queue.push_front({walls + step, nr, nc});
                    else queue.push_back({walls + step, nr, nc});
                }
            }
        }
        return cost[rows - 1][cols - 1];
    }
};
