#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxMoves(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<int> best(rows, 0);
        for (int c = cols - 2; c >= 0; c--) {
            vector<int> next(rows, 0);
            for (int r = 0; r < rows; r++) {
                for (int nr = r - 1; nr <= r + 1; nr++) {
                    if (nr >= 0 && nr < rows && grid[nr][c + 1] > grid[r][c]) {
                        next[r] = max(next[r], best[nr] + 1);
                    }
                }
            }
            best = next;
        }
        return *max_element(best.begin(), best.end());
    }
};
