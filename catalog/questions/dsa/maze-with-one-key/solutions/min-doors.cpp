#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool canReachWithKey(vector<vector<int>>& grid) {
        int n = grid.size();
        const int INF = 2;
        vector<vector<int>> best(n, vector<int>(n, INF));
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (i == 0 && j == 0) {
                    best[0][0] = grid[0][0];
                    continue;
                }
                int prev = INF;
                if (i > 0) prev = min(prev, best[i - 1][j]);
                if (j > 0) prev = min(prev, best[i][j - 1]);
                best[i][j] = min(INF, prev + grid[i][j]);
            }
        }
        return best[n - 1][n - 1] <= 1;
    }
};
