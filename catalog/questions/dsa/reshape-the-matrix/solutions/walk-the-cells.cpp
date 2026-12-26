#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> matrixReshape(vector<vector<int>>& mat, int r, int c) {
        int m = mat.size(), n = mat[0].size();
        if (m * n != r * c) {
            return mat;
        }
        vector<vector<int>> result(r, vector<int>(c));
        for (int index = 0; index < m * n; index++) {
            int i = index / n, j = index % n;
            int row = index / c, col = index % c;
            int value = mat[i][j];
            result[row][col] = value;
        }
        return result;
    }
};
