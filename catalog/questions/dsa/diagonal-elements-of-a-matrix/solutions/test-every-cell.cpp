#include <vector>
using namespace std;

class Solution {
public:
    vector<int> diagonalElements(vector<vector<int>>& grid) {
        int rows = (int)grid.size();
        int cols = (int)grid[0].size();
        vector<int> out;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (r == c) out.push_back(grid[r][c]);
            }
        }
        return out;
    }
};
