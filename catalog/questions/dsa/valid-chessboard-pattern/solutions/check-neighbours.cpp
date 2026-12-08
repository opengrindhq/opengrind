#include <vector>
using namespace std;

class Solution {
public:
    bool isValidChessboard(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (c + 1 < cols && grid[r][c] == grid[r][c + 1]) return false;
                if (r + 1 < rows && grid[r][c] == grid[r + 1][c]) return false;
            }
        }
        return true;
    }
};
