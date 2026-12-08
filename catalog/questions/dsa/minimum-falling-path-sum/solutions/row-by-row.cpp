#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minFallingPathSum(vector<vector<int>>& matrix) {
        int n = matrix.size();
        vector<int> best = matrix[0];
        for (int i = 1; i < n; i++) {
            vector<int> next(n);
            for (int j = 0; j < n; j++) {
                int lo = max(j - 1, 0), hi = min(j + 1, n - 1);
                int cheapest = best[lo];
                for (int k = lo + 1; k <= hi; k++) {
                    cheapest = min(cheapest, best[k]);
                }
                next[j] = matrix[i][j] + cheapest;
            }
            best = next;
        }
        return *min_element(best.begin(), best.end());
    }
};
