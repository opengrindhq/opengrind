#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxIncreaseKeepingSkyline(vector<vector<int>>& grid) {
        int n = grid.size();
        int total = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                // Look up the tallest in this building's row and column again for every building.
                int rowTallest = 0, colTallest = 0;
                for (int i = 0; i < n; i++) {
                    rowTallest = max(rowTallest, grid[r][i]);
                    colTallest = max(colTallest, grid[i][c]);
                }
                int cap = min(rowTallest, colTallest);
                int gain = cap - grid[r][c];
                total += gain;
            }
        }
        return total;
    }
};
