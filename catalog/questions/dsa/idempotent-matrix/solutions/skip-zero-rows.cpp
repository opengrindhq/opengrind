#include <vector>
using namespace std;

class Solution {
public:
    bool isIdempotent(vector<vector<int>>& matrix) {
        int n = matrix.size();
        for (int i = 0; i < n; i++) {
            vector<int> row(n, 0);
            for (int k = 0; k < n; k++) {
                int a = matrix[i][k];
                if (a != 0) {
                    for (int j = 0; j < n; j++) row[j] += a * matrix[k][j];
                }
            }
            for (int j = 0; j < n; j++) {
                if (row[j] != matrix[i][j]) return false;
            }
        }
        return true;
    }
};
