#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
    // The smallest total from this cell to the finish, counting both.
    int walk(const vector<vector<int>>& grid, int r, int c) {
        int rows = grid.size();
        int cols = grid[0].size();
        int value = grid[r][c];
        int total;
        if (r == rows - 1 && c == cols - 1) {
            total = value;  // the finish: nothing left to add
            return total;
        }
        int best = INT_MAX;
        string move;
        if (r + 1 < rows) {
            move = "down";
            int down = walk(grid, r + 1, c);
            best = down;
        }
        if (c + 1 < cols) {
            move = "right";
            int right = walk(grid, r, c + 1);
            best = min(best, right);
        }
        total = value + best;
        return total;
    }

public:
    int minPathSum(vector<vector<int>>& grid) {
        int answer = walk(grid, 0, 0);
        return answer;
    }
};
