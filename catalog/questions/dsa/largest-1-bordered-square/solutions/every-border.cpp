#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largest1BorderedSquare(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        int best = 0;  // side length of the largest bordered square found so far
        for (int top = 0; top < rows; top++) {
            for (int left = 0; left < cols; left++) {
                int room = min(rows - top, cols - left);
                for (int size = best + 1; size <= room; size++) {
                    int bottom = top + size - 1, right = left + size - 1;
                    bool bordered = true;
                    for (int c = left; c <= right; c++) {
                        if (!grid[top][c] || !grid[bottom][c]) bordered = false;
                    }
                    for (int r = top; r <= bottom; r++) {
                        if (!grid[r][left] || !grid[r][right]) bordered = false;
                    }
                    if (bordered) best = size;
                }
            }
        }
        return best * best;
    }
};
