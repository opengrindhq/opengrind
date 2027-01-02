#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> fillSpecialGrid(int n) {
        int size = 1 << n;
        vector<vector<int>> grid(size, vector<int>(size, 0));
        int span = size;
        while (span > 1) {
            int half = span / 2;
            int block = half * half;
            // What a cell gains for the quarter it is in, in every square of side span.
            int adds[2][2] = {{3 * block, 0}, {2 * block, block}};
            for (int r = 0; r < size; r++) {
                int down = r / half % 2;  // 0 in the top half of its square, 1 in the bottom half
                int* gains = adds[down];
                for (int c = 0; c < size; c++) {
                    grid[r][c] += gains[c / half % 2];
                }
            }
            span = half;
        }
        return grid;
    }
};
