#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperationsToWriteY(vector<vector<int>>& grid) {
        int n = grid.size(), mid = n / 2;
        vector<vector<bool>> onY(n, vector<bool>(n));
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                onY[r][c] = (r <= mid && (c == r || c == n - 1 - r)) || (c == mid && r >= mid);
            }
        }
        int best = INT_MAX;
        for (int yValue = 0; yValue < 3; yValue++) {
            for (int otherValue = 0; otherValue < 3; otherValue++) {
                if (yValue == otherValue) continue;
                vector<pair<int, int>> toChange;
                for (int r = 0; r < n; r++) {
                    for (int c = 0; c < n; c++) {
                        int wanted = onY[r][c] ? yValue : otherValue;
                        if (grid[r][c] != wanted) toChange.push_back({r, c});
                    }
                }
                int cost = toChange.size();
                best = min(best, cost);
            }
        }
        return best;
    }
};
