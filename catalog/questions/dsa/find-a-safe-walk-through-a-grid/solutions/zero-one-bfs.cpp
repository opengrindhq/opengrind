#include <array>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    bool findSafeWalk(vector<vector<int>>& grid, int health) {
        int m = grid.size(), n = grid[0].size();
        const int INF = 1000000000;
        vector<vector<int>> best(m, vector<int>(n, INF));
        best[0][0] = grid[0][0];
        deque<array<int, 3>> queue;  // damage so far, row, column
        queue.push_back({grid[0][0], 0, 0});
        int di[4] = {1, -1, 0, 0};
        int dj[4] = {0, 0, 1, -1};
        while (!queue.empty()) {
            auto [damage, i, j] = queue.front();
            queue.pop_front();
            for (int k = 0; k < 4; k++) {
                int a = i + di[k], b = j + dj[k];
                if (a < 0 || a >= m || b < 0 || b >= n) continue;
                int cost = damage + grid[a][b];
                if (cost < best[a][b]) {
                    best[a][b] = cost;
                    if (grid[a][b] == 0) queue.push_front({cost, a, b});
                    else queue.push_back({cost, a, b});
                }
            }
        }
        return best[m - 1][n - 1] < health;
    }
};
