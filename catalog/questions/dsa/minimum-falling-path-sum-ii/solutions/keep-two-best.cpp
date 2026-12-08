#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minFallingPathSum(vector<vector<int>>& grid) {
        int n = grid.size();
        // Cheapest sum ending in the row above, the column it ends in, and the cheapest one elsewhere.
        int best = 0, bestCol = -1, runnerUp = 0;
        for (const vector<int>& row : grid) {
            vector<int> costs(n);
            for (int j = 0; j < n; j++) {
                costs[j] = row[j] + (j == bestCol ? runnerUp : best);
            }
            bestCol = min_element(costs.begin(), costs.end()) - costs.begin();
            best = costs[bestCol];
            runnerUp = INT_MAX;
            for (int j = 0; j < n; j++) {
                if (j != bestCol) runnerUp = min(runnerUp, costs[j]);
            }
        }
        return best;
    }
};
