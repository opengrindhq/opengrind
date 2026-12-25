#include <vector>
using namespace std;

class Solution {
public:
    int numSpecial(vector<vector<int>>& mat) {
        int m = mat.size(), n = mat[0].size();
        vector<int> rowOnes(m, 0), colOnes(n, 0);
        // First pass: each 1 adds one to its row's count and one to its column's.
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++) {
                rowOnes[i] += mat[i][j];
                colOnes[j] += mat[i][j];
            }
        // Second pass: a 1 is special when both of its counts are only itself.
        int count = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (mat[i][j] == 1) {
                    int inRow = rowOnes[i], inCol = colOnes[j];
                    if (inRow == 1 && inCol == 1) count++;
                }
        return count;
    }
};
