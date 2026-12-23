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
        int start = grid[0][0] + grid[0][cols - 1];
        best[0][cols - 1] = start;
        for (int row = 1; row < rows; row++) {
            vector<vector<int>> filled(cols, vector<int>(cols, unreachable));
            for (int a = 0; a < cols; a++) {
                int aFrom = max(0, a - 1), aTo = min(cols - 1, a + 1);
                for (int b = 0; b < cols; b++) {
                    int bFrom = max(0, b - 1), bTo = min(cols - 1, b + 1);
                    int prev = unreachable;
                    for (int x = aFrom; x <= aTo; x++)
                        for (int y = bFrom; y <= bTo; y++)
                            prev = max(prev, best[x][y]);
                    if (prev == unreachable) continue;
                    int gain = (a == b) ? grid[row][a] : grid[row][a] + grid[row][b];
                    int total = prev + gain;
                    filled[a][b] = total;
                }
            }
            best.swap(filled);
        }
        int result = 0;
        for (const auto& line : best)
            for (int value : line) result = max(result, value);
        return result;
    }
};
