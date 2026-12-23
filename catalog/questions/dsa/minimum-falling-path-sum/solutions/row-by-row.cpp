#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minFallingPathSum(vector<vector<int>>& matrix) {
        int n = matrix.size();
        vector<int> best = matrix[0];  // a path that ends in the top row is just that cell
        for (int i = 1; i < n; i++) {
            vector<int> above = best;  // the smallest sums for the row above
            for (int j = 0; j < n; j++) {
                // The cells above that can step to column j, kept inside the grid.
                int lo = max(j - 1, 0), hi = min(j + 1, n - 1);
                int cheapest = above[lo];
                for (int k = lo + 1; k <= hi; k++) {
                    cheapest = min(cheapest, above[k]);
                }
                best[j] = matrix[i][j] + cheapest;
            }
        }
        return *min_element(best.begin(), best.end());
    }
};
