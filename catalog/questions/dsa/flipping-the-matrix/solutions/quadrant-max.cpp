#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTopLeftSum(vector<vector<int>>& matrix) {
        int size = matrix.size();
        int half = size / 2;
        int total = 0;
        for (int i = 0; i < half; i++) {
            for (int j = 0; j < half; j++) {
                int a = matrix[i][j], b = matrix[i][size - 1 - j];
                int c = matrix[size - 1 - i][j], d = matrix[size - 1 - i][size - 1 - j];
                total += max(max(a, b), max(c, d));
            }
        }
        return total;
    }
};
