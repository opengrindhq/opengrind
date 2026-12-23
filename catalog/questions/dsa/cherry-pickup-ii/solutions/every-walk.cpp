#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int cherryPickup(vector<vector<int>>& grid) {
        int answer = walk(grid, 0, 0, (int)grid[0].size() - 1);
        return answer;
    }

private:
    // The most cherries from this row down, with the robots in columns a and b.
    int walk(const vector<vector<int>>& grid, int row, int a, int b) {
        int rows = grid.size(), cols = grid[0].size();
        int here = (a == b) ? grid[row][a] : grid[row][a] + grid[row][b];
        if (row == rows - 1) return here;
        int below = 0;
        for (int x = max(0, a - 1); x <= min(cols - 1, a + 1); x++)
            for (int y = max(0, b - 1); y <= min(cols - 1, b + 1); y++)
                below = max(below, walk(grid, row + 1, x, y));
        int total = here + below;
        return total;
    }
};
