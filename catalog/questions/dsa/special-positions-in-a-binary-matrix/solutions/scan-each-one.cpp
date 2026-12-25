#include <vector>
using namespace std;

class Solution {
    // Read along row i, then down column j, for a 1 other than this one.
    bool isSpecial(const vector<vector<int>>& mat, int i, int j) {
        for (int c = 0; c < (int)mat[0].size(); c++)
            if (c != j && mat[i][c] == 1) return false;
        for (int r = 0; r < (int)mat.size(); r++)
            if (r != i && mat[r][j] == 1) return false;
        return true;
    }

public:
    int numSpecial(vector<vector<int>>& mat) {
        int m = mat.size(), n = mat[0].size();
        int count = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (mat[i][j] == 1 && isSpecial(mat, i, j)) count++;
        return count;
    }
};
