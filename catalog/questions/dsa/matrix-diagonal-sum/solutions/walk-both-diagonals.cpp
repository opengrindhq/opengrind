#include <vector>
using namespace std;

class Solution {
public:
    int diagonalSum(vector<vector<int>>& mat) {
        int n = mat.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            int mirror = n - 1 - i;
            int first = mat[i][i];
            int second = mat[i][mirror];
            total += first + second;
        }
        // For an odd size, the middle cell was added once for each diagonal.
        if (n % 2 == 1) {
            int shared = mat[n / 2][n / 2];
            total -= shared;
        }
        return total;
    }
};
