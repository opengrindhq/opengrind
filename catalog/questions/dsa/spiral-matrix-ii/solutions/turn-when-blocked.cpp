#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> generateMatrix(int n) {
        vector<vector<int>> grid(n, vector<int>(n, 0));
        // Right, down, left, up: each turn moves to the next direction, clockwise.
        int steps[4][2] = {{0, 1}, {1, 0}, {0, -1}, {-1, 0}};
        int row = 0, col = 0, d = 0;
        for (int value = 1; value <= n * n; value++) {
            grid[row][col] = value;
            int nr = row + steps[d][0], nc = col + steps[d][1];
            // Turn when the cell ahead is off the grid or already filled.
            if (nr < 0 || nr >= n || nc < 0 || nc >= n || grid[nr][nc] != 0) {
                d = (d + 1) % 4;
            }
            row += steps[d][0];
            col += steps[d][1];
        }
        return grid;
    }
};
