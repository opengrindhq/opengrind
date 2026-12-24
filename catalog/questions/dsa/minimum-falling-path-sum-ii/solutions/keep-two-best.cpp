#include <vector>
using namespace std;

class Solution {
public:
    int minFallingPathSum(vector<vector<int>>& grid) {
        int n = grid.size();
        // From the row above: its smallest sum, that sum's column, and the smallest sum in any other column.
        int best = 0, bestCol = -1, runnerUp = 0;
        for (const vector<int>& row : grid) {
            vector<int> sums(n);
            for (int j = 0; j < n; j++) {
                sums[j] = row[j] + (j == bestCol ? runnerUp : best);
            }
            bestCol = 0;
            for (int j = 1; j < n; j++) {
                if (sums[j] < sums[bestCol]) bestCol = j;
            }
            best = sums[bestCol];
            // Start from any other column. A one-cell grid has none, and no row below to need one.
            int runnerCol = bestCol == 0 ? n - 1 : 0;
            for (int j = 0; j < n; j++) {
                if (j != bestCol && sums[j] < sums[runnerCol]) runnerCol = j;
            }
            runnerUp = sums[runnerCol];
        }
        return best;
    }
};
