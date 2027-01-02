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
                int best = matrix[i][j];
                for (int row = 0; row < size; row++) {
                    for (int col = 0; col < size; col++) {
                        bool rowFits = row == i || row == farRow;
                        bool colFits = col == j || col == farCol;
                        if (rowFits && colFits) {
                            best = max(best, matrix[row][col]);
                        }
                    }
                }
                total += best;
            }
        }
        return total;
    }
};
