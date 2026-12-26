#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxMoves(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        // A cell's count is the most steps you can make from it. best holds one column of counts.
        vector<int> best(rows, 0);
        for (int c = cols - 2; c >= 0; c--) {
            vector<int> after = best;  // the counts of the column to the right
            best.assign(rows, 0);
            for (int r = 0; r < rows; r++) {
                int here = grid[r][c];
                int up = r - 1, down = r + 1, right = c + 1;
                for (int nr = up; nr <= down; nr++) {
                    if (nr >= 0 && nr < rows && grid[nr][right] > here) {
                        best[r] = max(best[r], after[nr] + 1);
                    }
                }
            }
        }
        return *max_element(best.begin(), best.end());
    }
};
