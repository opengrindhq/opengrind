#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> rotateMatrixRight(vector<vector<int>>& mat, int k) {
        int n = mat.size(), m = mat[0].size();
        int s = k % m;
        vector<vector<int>> out(n, vector<int>(m));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                out[i][j] = mat[i][(j - s + m) % m];
        return out;
    }
};
