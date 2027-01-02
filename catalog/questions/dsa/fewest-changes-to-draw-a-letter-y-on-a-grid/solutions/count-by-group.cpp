#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperationsToWriteY(vector<vector<int>>& grid) {
        int n = grid.size(), mid = n / 2;
        int yCounts[3] = {0, 0, 0}, otherCounts[3] = {0, 0, 0};
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                bool onY = (r <= mid && (c == r || c == n - 1 - r)) || (c == mid && r >= mid);
                if (onY) yCounts[grid[r][c]]++;
                else otherCounts[grid[r][c]]++;
            }
        }
        int yTotal = yCounts[0] + yCounts[1] + yCounts[2];
        int otherTotal = otherCounts[0] + otherCounts[1] + otherCounts[2];
        int best = INT_MAX;
        for (int yValue = 0; yValue < 3; yValue++) {
            for (int otherValue = 0; otherValue < 3; otherValue++) {
                if (yValue == otherValue) continue;
                int yChanges = yTotal - yCounts[yValue];
                int otherChanges = otherTotal - otherCounts[otherValue];
                int cost = yChanges + otherChanges;
                best = min(best, cost);
            }
        }
        return best;
    }
};
