#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    bool onlyOnes(vector<vector<char>>& matrix, int r1, int c1, int r2, int c2) {
        for (int r = r1; r <= r2; r++) {
            for (int c = c1; c <= c2; c++) {
                if (matrix[r][c] != '1') return false;
            }
        }
        return true;
    }

public:
    int maximalRectangle(vector<vector<char>>& matrix) {
        int rows = matrix.size();
        int cols = matrix[0].size();
        int best = 0;
        for (int r1 = 0; r1 < rows; r1++) {
            for (int c1 = 0; c1 < cols; c1++) {
                int largest = 0;  // the largest rectangle with this top-left corner
                int tall = 0;
                int wide = 0;
                for (int r2 = r1; r2 < rows; r2++) {
                    for (int c2 = c1; c2 < cols; c2++) {
                        if (onlyOnes(matrix, r1, c1, r2, c2)) {
                            int height = r2 - r1 + 1;
                            int width = c2 - c1 + 1;
                            int area = height * width;
                            if (area > largest) {
                                largest = area;
                                tall = height;
                                wide = width;
                            }
                        }
                    }
                }
                best = max(best, largest);
            }
        }
        return best;
    }
};
