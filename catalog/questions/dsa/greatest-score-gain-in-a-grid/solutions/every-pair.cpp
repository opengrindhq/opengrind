#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int greatestScoreGain(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        const int INF = INT_MAX;
        int best = INT_MIN;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                // before: the lowest value among all the cells a move to (i, j) can start from.
                int before = INF;
                for (int a = 0; a <= i; a++) {
                    for (int b = 0; b <= j; b++) {
                        if (a < i || b < j) before = min(before, grid[a][b]);
                    }
                }
                if (before < INF) {
                    int gain = grid[i][j] - before;
                    best = max(best, gain);
                }
            }
        }
        return best;
    }
};
