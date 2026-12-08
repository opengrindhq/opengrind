#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countSquares(vector<vector<int>>& matrix) {
        int rows = matrix.size(), cols = matrix[0].size();
        vector<vector<int>> best(rows, vector<int>(cols, 0));
        int total = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (matrix[r][c] == 0) continue;
                if (r == 0 || c == 0) {
                    best[r][c] = 1;
                } else {
                    best[r][c] = 1 + min({best[r - 1][c], best[r][c - 1], best[r - 1][c - 1]});
                }
                total += best[r][c];
            }
        }
        return total;
    }
};
