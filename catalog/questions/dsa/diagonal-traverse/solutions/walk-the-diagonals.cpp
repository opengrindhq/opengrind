#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findDiagonalOrder(vector<vector<int>>& mat) {
        int m = mat.size(), n = mat[0].size();
        vector<int> out;
        out.reserve(m * n);
        for (int d = 0; d < m + n - 1; d++) {
            // Diagonal d holds the cells with row + column = d that lie inside the matrix.
            int top = max(0, d - (n - 1));
            int bottom = min(m - 1, d);
            if (d % 2 == 1) {  // odd: from the top-right end down to the bottom-left end
                for (int r = top; r <= bottom; r++) out.push_back(mat[r][d - r]);
            } else {  // even: from the bottom-left end up to the top-right end
                for (int r = bottom; r >= top; r--) out.push_back(mat[r][d - r]);
            }
        }
        return out;
    }
};
