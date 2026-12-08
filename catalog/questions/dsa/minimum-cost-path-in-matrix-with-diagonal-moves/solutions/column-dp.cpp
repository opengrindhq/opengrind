#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minPathCost(vector<vector<int>>& grid) {
        int n = grid.size(), m = grid[0].size();
        const int INF = 1000000000;
        vector<int> best(n, INF);
        best[n - 1] = grid[n - 1][0];
        for (int c = 1; c < m; c++) {
            vector<int> next(n, INF);
            for (int r = 0; r < n; r++) {
                int cheapest = INF;
                for (int pr = r - 1; pr <= r + 1; pr++) {
                    if (pr >= 0 && pr < n) cheapest = min(cheapest, best[pr]);
                }
                if (cheapest < INF) next[r] = cheapest + grid[r][c];
            }
            best = next;
        }
        return best[n - 1];
    }
};
