#include <vector>
using namespace std;

class Solution {
public:
    bool canReach(vector<vector<int>>& grid, int x, int y) {
        int n = grid.size();
        vector<vector<bool>> reach(n, vector<bool>(n, false));
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 0) continue; // an obstacle: the robot can never stand here
                if (r == 0 && c == 0) {
                    reach[r][c] = true; // the start: the robot is already here
                    continue;
                }
                bool above = r > 0 && reach[r - 1][c]; // can it arrive with a move down?
                bool left = c > 0 && reach[r][c - 1]; // can it arrive with a move right?
                reach[r][c] = above || left;
            }
        }
        return reach[x][y];
    }
};
