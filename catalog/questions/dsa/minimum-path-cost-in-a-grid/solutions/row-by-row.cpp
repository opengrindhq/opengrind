#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minPathCost(vector<vector<int>>& grid, vector<vector<int>>& moveCost) {
        int m = grid.size(), n = grid[0].size();
        vector<int> cost = grid[0];
        for (int r = 1; r < m; r++) {
            vector<int> next(n);
            for (int j = 0; j < n; j++) {
                int best = cost[0] + moveCost[grid[r - 1][0]][j];
                for (int i = 1; i < n; i++)
                    best = min(best, cost[i] + moveCost[grid[r - 1][i]][j]);
                next[j] = best + grid[r][j];
            }
            cost = next;
        }
        return *min_element(cost.begin(), cost.end());
    }
};
