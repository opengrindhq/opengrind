#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCoveredRows(vector<vector<int>>& matrix, int numSelect) {
        int cols = (int)matrix[0].size();
        vector<int> rowMasks;
        for (auto& row : matrix) {
            int mask = 0;
            for (int j = 0; j < cols; j++) {
                if (row[j] == 1) mask |= 1 << j;
            }
            rowMasks.push_back(mask);
        }
        int best = 0;
        for (int chosen = 0; chosen < (1 << cols); chosen++) {
            int size = __builtin_popcount(chosen);
            if (size != numSelect) continue;
            int covered = 0;
            for (int mask : rowMasks) {
                int outside = mask & ~chosen;  // the row's 1-columns that weren't picked
                if (outside == 0) covered++;
            }
            best = max(best, covered);
        }
        return best;
    }
};
