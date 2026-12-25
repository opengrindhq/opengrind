#include <vector>
using namespace std;

class Solution {
public:
    bool isIdempotent(vector<vector<int>>& matrix) {
        int n = matrix.size();
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                int total = 0;
                for (int k = 0; k < n; k++) total += matrix[i][k] * matrix[k][j];
                if (total != matrix[i][j]) return false;
            }
        }
        return true;
    }
};
