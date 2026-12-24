#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<vector<int>> matrixBlockSum(vector<vector<int>>& mat, int k) {
        int m = mat.size(), n = mat[0].size();
        vector<vector<int>> table(m + 1, vector<int>(n + 1, 0));
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                int above = table[r][c + 1], left = table[r + 1][c], corner = table[r][c];
                int total = mat[r][c] + above + left - corner;
                table[r + 1][c + 1] = total;
            }
        }
        vector<vector<int>> answer(m, vector<int>(n, 0));
        for (int i = 0; i < m; i++) {
            int r1 = max(0, i - k), r2 = min(m - 1, i + k);
            for (int j = 0; j < n; j++) {
                int c1 = max(0, j - k), c2 = min(n - 1, j + k);
                int whole = table[r2 + 1][c2 + 1];
                int above = table[r1][c2 + 1], left = table[r2 + 1][c1], corner = table[r1][c1];
                answer[i][j] = whole - above - left + corner;
            }
        }
        return answer;
    }
};
