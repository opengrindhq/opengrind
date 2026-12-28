#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getBiggestThree(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        set<int> sums;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                sums.insert(grid[r][c]);
                for (int k = 1; r - k >= 0 && r + k < m && c - k >= 0 && c + k < n; k++) {
                    int top = r - k, bottom = r + k, left = c - k, right = c + k;
                    int total = 0;
                    // Walk the four sides at once, clockwise. Each side starts on a corner and stops before the next one.
                    for (int t = 0; t < k; t++) {
                        total += grid[top + t][c + t] + grid[r + t][right - t];
                        total += grid[bottom - t][c - t] + grid[r - t][left + t];
                    }
                    sums.insert(total);
                }
            }
        }
        vector<int> best;
        for (auto it = sums.rbegin(); it != sums.rend() && best.size() < 3; ++it) best.push_back(*it);
        return best;
    }
};
