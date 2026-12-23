#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    // The smallest sum of a path from this cell to the bottom row.
    int cheapestFrom(const vector<vector<int>>& matrix, int row, int col) {
        int n = matrix.size();
        int value = matrix[row][col];
        if (row == n - 1) {
            return value;
        }
        int cheapest = INT_MAX;
        for (int nextCol = max(col - 1, 0); nextCol <= min(col + 1, n - 1); nextCol++) {
            int below = cheapestFrom(matrix, row + 1, nextCol);
            cheapest = min(cheapest, below);
        }
        return value + cheapest;
    }

public:
    int minFallingPathSum(vector<vector<int>>& matrix) {
        int n = matrix.size();
        int best = INT_MAX;
        for (int top = 0; top < n; top++) {
            int total = cheapestFrom(matrix, 0, top);
            best = min(best, total);
        }
        return best;
    }
};
