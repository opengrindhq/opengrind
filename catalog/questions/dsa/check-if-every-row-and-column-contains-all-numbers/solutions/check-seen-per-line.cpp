#include <vector>
using namespace std;

class Solution {
public:
    bool checkValid(vector<vector<int>>& matrix) {
        int n = matrix.size();
        for (int i = 0; i < n; i++) {
            vector<bool> rowSeen(n + 1, false);
            vector<bool> colSeen(n + 1, false);
            for (int j = 0; j < n; j++) {
                int rVal = matrix[i][j];
                int cVal = matrix[j][i];
                if (rowSeen[rVal] || colSeen[cVal]) {
                    return false;
                }
                rowSeen[rVal] = true;
                colSeen[cVal] = true;
            }
        }
        return true;
    }
};
