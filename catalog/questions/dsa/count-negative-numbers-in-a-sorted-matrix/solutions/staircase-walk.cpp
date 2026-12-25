#include <vector>
using namespace std;

class Solution {
public:
    int countNegatives(vector<vector<int>>& grid) {
        int cols = grid[0].size();
        int col = cols - 1;
        int total = 0;
        for (const auto& row : grid) {
            while (col >= 0 && row[col] < 0) {
                col--;
            }
            int count = cols - 1 - col;  // every cell right of col is negative
            total += count;
        }
        return total;
    }
};
