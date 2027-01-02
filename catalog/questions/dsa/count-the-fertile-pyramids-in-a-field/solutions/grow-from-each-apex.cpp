#include <vector>
using namespace std;

class Solution {
public:
    int countPyramids(vector<vector<int>>& grid) {
        int rows = grid.size();
        int cols = grid[0].size();
        int count = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int added = 0;
                if (grid[r][c]) {
                    int pyramid = grow(grid, r, c, 1);
                    int inverse = grow(grid, r, c, -1);
                    added = (pyramid - 1) + (inverse - 1);
                }
                count += added;
            }
        }
        return count;
    }

private:
    // How many rows fit, starting at a fertile apex and moving by `step`, each row one cell wider on both sides.
    static int grow(const vector<vector<int>>& grid, int r, int c, int step) {
        int rows = grid.size();
        int cols = grid[0].size();
        int height = 1;
        while (true) {
            int row = r + height * step;
            int left = c - height;
            int right = c + height;
            if (row < 0 || row >= rows || left < 0 || right >= cols) return height;
            for (int col = left; col <= right; col++) {
                if (!grid[row][col]) return height;
            }
            height++;
        }
    }
};
