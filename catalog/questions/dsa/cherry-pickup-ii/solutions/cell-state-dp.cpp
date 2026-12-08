#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int cherryPickup(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        const int unreachable = -1;  // cherry totals are never negative
        // best[a][b]: most cherries with the robots in columns a and b on the current row
        vector<vector<int>> best(cols, vector<int>(cols, unreachable));
        best[0][cols - 1] = grid[0][0] + grid[0][cols - 1];
        for (int row = 1; row < rows; row++) {
            vector<vector<int>> next(cols, vector<int>(cols, unreachable));
            for (int a = 0; a < cols; a++)
                for (int b = 0; b < cols; b++) {
                    int prev = unreachable;
                    for (int x = max(0, a - 1); x <= min(cols - 1, a + 1); x++)
                        for (int y = max(0, b - 1); y <= min(cols - 1, b + 1); y++)
                            prev = max(prev, best[x][y]);
                    if (prev == unreachable) continue;
                    int gain = (a == b) ? grid[row][a] : grid[row][a] + grid[row][b];
                    next[a][b] = prev + gain;
                }
            best.swap(next);
        }
        int result = 0;
        for (const auto& line : best)
            for (int value : line) result = max(result, value);
        return result;
    }
};
