#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<vector<int>> matrixBlockSum(vector<vector<int>>& mat, int k) {
        int m = mat.size(), n = mat[0].size();
        vector<vector<int>> answer(m, vector<int>(n, 0));
        for (int i = 0; i < m; i++) {
            int r1 = max(0, i - k), r2 = min(m - 1, i + k);
            for (int j = 0; j < n; j++) {
                int c1 = max(0, j - k), c2 = min(n - 1, j + k);
                int total = 0;
                for (int r = r1; r <= r2; r++) {
                    for (int c = c1; c <= c2; c++) {
                        total += mat[r][c];
                    }
                }
                answer[i][j] = total;
            }
        }
        return answer;
    }
};
