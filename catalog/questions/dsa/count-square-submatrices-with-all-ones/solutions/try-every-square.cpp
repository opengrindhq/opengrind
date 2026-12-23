#include <vector>
using namespace std;

class Solution {
public:
    int countSquares(vector<vector<int>>& matrix) {
        int rows = matrix.size(), cols = matrix[0].size();
        int total = 0;
        for (int top = 0; top < rows; top++) {
            for (int left = 0; left < cols; left++) {
                int side = 1;
                int found = 0;
                while (top + side <= rows && left + side <= cols) {
                    bool blockOk = true;
                    for (int r = top; r < top + side && blockOk; r++) {
                        for (int c = left; c < left + side && blockOk; c++) {
                            if (matrix[r][c] != 1) blockOk = false;
                        }
                    }
                    if (!blockOk) break;
                    found++;
                    side++;
                }
                total += found;
            }
        }
        return total;
    }
};
