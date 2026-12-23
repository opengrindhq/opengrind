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
                    int above = best[r - 1][c], left = best[r][c - 1];
                    int diagonal = best[r - 1][c - 1];
                    int smallest = min({above, left, diagonal});
                    best[r][c] = 1 + smallest;
                }
                total += best[r][c];
            }
        }
        return total;
    }
};
