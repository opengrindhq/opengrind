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
        deque<pair<int, int>> dq;
        dq.push_back({0, 0});
        int di[4] = {1, -1, 0, 0};
        int dj[4] = {0, 0, 1, -1};
        while (!dq.empty()) {
            auto [i, j] = dq.front();
            dq.pop_front();
            for (int k = 0; k < 4; k++) {
                int a = i + di[k], b = j + dj[k];
                if (a < 0 || a >= m || b < 0 || b >= n) continue;
                int cost = best[i][j] + grid[a][b];
                if (cost < best[a][b]) {
                    best[a][b] = cost;
                    if (grid[a][b] == 0) dq.push_front({a, b});
                    else dq.push_back({a, b});
                }
            }
        }
        return best[m - 1][n - 1] < health;
    }
};
