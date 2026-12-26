#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int matrixScore(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        int best = 0;
        // Bit i of rowMask says whether row i is flipped, and bit j of colMask does the same for column j.
        for (int rowMask = 0; rowMask < (1 << m); rowMask++) {
            int rowBest = 0;
            for (int colMask = 0; colMask < (1 << n); colMask++) {
                int total = 0;
                for (int i = 0; i < m; i++) {
                    int rowFlip = (rowMask >> i) & 1;
                    for (int j = 0; j < n; j++) {
                        int bit = grid[i][j] ^ rowFlip ^ ((colMask >> j) & 1);
                        total += bit << (n - 1 - j);
                    }
                }
                rowBest = max(rowBest, total);
            }
            best = max(best, rowBest);
        }
        return best;
    }
};
