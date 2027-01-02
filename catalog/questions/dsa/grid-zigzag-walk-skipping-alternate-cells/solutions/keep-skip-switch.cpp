#include <vector>
using namespace std;

class Solution {
public:
    vector<int> zigzagTraversal(vector<vector<int>>& grid) {
        vector<int> kept;
        bool keep = true;  // set once, before the first row: it carries on from row to row
        for (int r = 0; r < (int)grid.size(); r++) {
            int width = (int)grid[r].size();
            for (int step = 0; step < width; step++) {
                int c = r % 2 == 0 ? step : width - 1 - step;
                int value = grid[r][c];
                if (keep) {
                    kept.push_back(value);
                }
                keep = !keep;
            }
        }
        return kept;
    }
};
