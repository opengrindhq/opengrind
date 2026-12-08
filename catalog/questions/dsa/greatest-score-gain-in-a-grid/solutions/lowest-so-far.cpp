#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int greatestScoreGain(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        const int INF = INT_MAX;
        vector<vector<int>> lowest(m, vector<int>(n, INF));
        int best = INT_MIN;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int before = INF;
                if (i > 0) before = min(before, lowest[i - 1][j]);
                if (j > 0) before = min(before, lowest[i][j - 1]);
                if (before != INF) best = max(best, grid[i][j] - before);
                lowest[i][j] = min(grid[i][j], before);
            }
        }
        return best;
    }
};
