#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countPyramids(vector<vector<int>>& grid) {
        int rows = grid.size();
        // Pyramids from the bottom row up, then inverse pyramids from the top row down.
        return countApexes(grid, rows - 1, -1) + countApexes(grid, 0, 1);
    }

private:
    // Walk the rows from `first`, where the widest rows lie, toward the apexes. `below` and `height` have a
    // zero added at each end, so a cell on the edge sees barren ground outside the plot.
    static int countApexes(const vector<vector<int>>& grid, int first, int step) {
        int rows = grid.size();
        int cols = grid[0].size();
        vector<int> below(cols + 2, 0);
        int total = 0;
        for (int i = 0; i < rows; i++) {
            int r = first + i * step;
            vector<int> height(cols + 2, 0);
            for (int c = 0; c < cols; c++) {
                if (grid[r][c]) {
                    int smallest = min(below[c], min(below[c + 1], below[c + 2]));
                    height[c + 1] = smallest + 1;
                    total += smallest;
                }
            }
            below = height;
        }
        return total;
    }
};
