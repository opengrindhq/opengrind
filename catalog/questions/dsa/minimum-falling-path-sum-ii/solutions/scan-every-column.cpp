#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minFallingPathSum(vector<vector<int>>& grid) {
        int n = grid.size();
        vector<int> above(n, 0);  // the smallest sum of a path ending at each cell of the row above
        for (int r = 0; r < n; r++) {
            vector<int> sums(n);
            for (int j = 0; j < n; j++) {
                // The smallest sum above, in any column but this one. A one-cell grid has no other column.
                int fromCol = j == 0 ? n - 1 : 0;
                for (int k = 0; k < n; k++) {
                    if (k != j && above[k] < above[fromCol]) fromCol = k;
                }
                int total = grid[r][j] + above[fromCol];
                sums[j] = total;
            }
            above = sums;
        }
        int answer = *min_element(above.begin(), above.end());
        return answer;
    }
};
