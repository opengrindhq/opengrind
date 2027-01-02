#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countFlips(vector<vector<int>>& matrix) {
        int n = matrix.size();
        // List every zero before flipping anything, so a flipped cell is never taken for one.
        vector<pair<int, int>> zeros;
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++)
                if (matrix[r][c] == 0) zeros.push_back({r, c});
        vector<vector<int>> after = matrix;  // flip in a copy and leave the input as it was
        int total = 0;
        for (auto& zero : zeros) {
            int i = zero.first, j = zero.second;
            int fresh = 0;  // flips this zero adds
            for (int k = 0; k < n; k++) {
                // A 1 still left in the zero's row, then one in its column.
                if (after[i][k] == 1) { after[i][k] = 0; fresh++; }
                if (after[k][j] == 1) { after[k][j] = 0; fresh++; }
            }
            total += fresh;
        }
        return total;
    }
};
