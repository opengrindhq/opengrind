#include <vector>
using namespace std;

class Solution {
public:
    bool canReach(vector<vector<int>>& grid, int x, int y) {
        return search(grid, x, y, 0, 0);
    }

private:
    // Can the robot get from this cell to the target?
    bool search(const vector<vector<int>>& grid, int x, int y, int r, int c) {
        int n = grid.size();
        if (r == n || c == n || grid[r][c] == 0) return false;  // off the grid, or an obstacle
        if (r == x && c == y) return true;  // the target itself
        if (search(grid, x, y, r + 1, c)) return true;  // down
        return search(grid, x, y, r, c + 1);  // right
    }
};
