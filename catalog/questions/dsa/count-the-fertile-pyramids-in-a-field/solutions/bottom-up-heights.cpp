#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countPyramids(vector<vector<int>>& grid) {
        int rows = grid.size();
        int cols = grid[0].size();
        int total = 0;
        // Step -1 walks from the bottom row up, for pyramids. Step 1 walks from the top row down, for inverse pyramids.
        for (int step : {-1, 1}) {
            int first = step < 0 ? rows - 1 : 0;
            // `below` holds the heights of the row just finished. A zero added at each end stands for the barren
            // ground outside the plot.
            vector<int> below(cols + 2, 0);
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
        }
        return total;
    }
};
