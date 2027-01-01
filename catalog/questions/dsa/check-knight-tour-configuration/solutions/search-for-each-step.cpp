#include <algorithm>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    pair<int, int> find(const vector<vector<int>>& grid, int wanted) {
        // Look row by row until the wanted step number turns up.
        int n = (int)grid.size();
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == wanted) return {r, c};
            }
        }
        return {-1, -1};
    }

public:
    bool checkValidGrid(vector<vector<int>>& grid) {
        int n = (int)grid.size();
        if (grid[0][0] != 0) return false;
        int row = 0, col = 0;  // where the knight stands now
        for (int step = 0; step < n * n - 1; step++) {
            int nextStep = step + 1;
            auto [nextRow, nextCol] = find(grid, nextStep);
            int rowGap = abs(row - nextRow);
            int colGap = abs(col - nextCol);
            if (min(rowGap, colGap) != 1 || max(rowGap, colGap) != 2) return false;
            row = nextRow;
            col = nextCol;
        }
        return true;
    }
};
