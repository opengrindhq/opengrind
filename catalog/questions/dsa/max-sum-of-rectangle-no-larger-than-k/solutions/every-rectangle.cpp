#include <vector>
using namespace std;

class Solution {
public:
    int maxSumSubmatrix(vector<vector<int>>& matrix, int k) {
        int rows = matrix.size(), cols = matrix[0].size();
        bool found = false;
        int best = 0;
        for (int top = 0; top < rows; top++) {
            for (int bottom = top; bottom < rows; bottom++) {
                for (int left = 0; left < cols; left++) {
                    for (int right = left; right < cols; right++) {
                        // Add up every cell of this rectangle directly.
                        int total = 0;
                        for (int r = top; r <= bottom; r++) {
                            for (int c = left; c <= right; c++) total += matrix[r][c];
                        }
                        if (total <= k && (!found || total > best)) {
                            best = total;
                            found = true;
                        }
                    }
                }
            }
        }
        return best;
    }
};
