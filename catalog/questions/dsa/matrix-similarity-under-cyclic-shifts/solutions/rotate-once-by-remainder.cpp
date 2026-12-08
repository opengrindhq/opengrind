class Solution {
public:
    bool areSimilar(vector<vector<int>>& mat, int k) {
        for (int i = 0; i < (int)mat.size(); i++) {
            const vector<int>& row = mat[i];
            int m = row.size();
            int s = k % m;
            if (i % 2 == 1) {
                s = (m - s) % m;  // a right shift by s is a left shift by m - s
            }
            for (int j = 0; j < m; j++) {
                if (row[(j + s) % m] != row[j]) {
                    return false;
                }
            }
        }
        return true;
    }
};
