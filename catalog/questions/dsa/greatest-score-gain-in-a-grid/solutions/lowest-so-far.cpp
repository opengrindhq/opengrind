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
                // The rectangles above and to the left together cover every cell a move here can start from.
                int above = i > 0 ? lowest[i - 1][j] : INF;
                int left = j > 0 ? lowest[i][j - 1] : INF;
                int before = min(above, left);
                if (before < INF) {
                    int gain = grid[i][j] - before;
                    best = max(best, gain);
                }
                lowest[i][j] = min(grid[i][j], before);
            }
        }
        return best;
    }
};
