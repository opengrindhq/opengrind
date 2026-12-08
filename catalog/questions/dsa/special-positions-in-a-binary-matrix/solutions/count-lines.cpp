#include <vector>
using namespace std;

class Solution {
public:
    int numSpecial(vector<vector<int>>& mat) {
        int m = mat.size(), n = mat[0].size();
        vector<int> rowOnes(m, 0), colOnes(n, 0);
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++) {
                rowOnes[i] += mat[i][j];
                colOnes[j] += mat[i][j];
            }
        int count = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (mat[i][j] == 1 && rowOnes[i] == 1 && colOnes[j] == 1) count++;
        return count;
    }
};
