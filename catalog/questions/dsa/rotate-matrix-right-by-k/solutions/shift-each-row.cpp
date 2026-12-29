#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> rotateMatrixRight(vector<vector<int>>& mat, int k) {
        int n = mat.size(), m = mat[0].size();
        int s = k % m;
        vector<vector<int>> out(n, vector<int>(m));
        for (int j = 0; j < m; j++) {
            int target = j + s;
            int place = target % m;
            for (int i = 0; i < n; i++)
                out[i][place] = mat[i][j];
        }
        return out;
    }
};
