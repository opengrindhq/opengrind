#include <vector>
using namespace std;

class Solution {
public:
    vector<int> simulateAnt(vector<vector<int>>& mat, int startRow, int startCol, int moves) {
        int n = mat.size();
        vector<vector<int>> grid = mat;
        // Facing 0 is east; each right turn adds one, so 1 is south, 2 west, 3 north.
        int dr[4] = {0, 1, 0, -1};
        int dc[4] = {1, 0, -1, 0};
        int row = startRow, col = startCol, facing = 0;
        for (int step = 0; step < moves; step++) {
            int value = grid[row][col];
            if (value == 1) facing = (facing + 1) % 4;
            else facing = (facing + 3) % 4;
            grid[row][col] ^= 1;  // flip the cell the ant is about to leave
            row += dr[facing];
            col += dc[facing];
            if (row < 0 || row >= n || col < 0 || col >= n) return {-1, -1};
        }
        return {row, col};
    }
};
