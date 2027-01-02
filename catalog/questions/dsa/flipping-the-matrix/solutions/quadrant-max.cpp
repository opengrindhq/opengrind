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
                int farRow = size - 1 - i;
                int farCol = size - 1 - j;
                int best = max(max(matrix[i][j], matrix[i][farCol]),
                               max(matrix[farRow][j], matrix[farRow][farCol]));
                total += best;
            }
        }
        return total;
    }
};
