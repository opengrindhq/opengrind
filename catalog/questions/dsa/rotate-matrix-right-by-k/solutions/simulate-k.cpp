#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> rotateMatrixRight(vector<vector<int>>& mat, int k) {
        int n = mat.size(), m = mat[0].size();
        vector<vector<int>> rows = mat;
        for (int rotation = 1; rotation <= k; rotation++) {
            vector<vector<int>> moved(n, vector<int>(m));
            for (int i = 0; i < n; i++) {
                moved[i][0] = rows[i][m - 1];
                for (int j = 1; j < m; j++)
                    moved[i][j] = rows[i][j - 1];
            }
            rows = moved;
        }
        return rows;
    }
};
