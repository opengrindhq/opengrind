#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int movesToChessboard(vector<vector<int>>& board) {
        int n = board.size();
        // Every row must be the top row or its opposite. The row's first cell says which.
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if ((board[i][j] ^ board[i][0] ^ board[0][j] ^ board[0][0]) != 0) return -1;
        auto lineMoves = [n](const vector<int>& values) {
            int ones = 0;
            int mismatch0 = 0;  // places that differ from 0, 1, 0, 1, ...
            for (int place = 0; place < n; place++) {
                ones += values[place];
                if (values[place] != place % 2) mismatch0++;
            }
            int mismatch1 = n - mismatch0;  // places that differ from 1, 0, 1, 0, ...
            int swaps;
            if (n % 2 == 0) {
                if (ones != n / 2) return -1;
                swaps = min(mismatch0, mismatch1) / 2;
            } else if (ones == n / 2) {
                swaps = mismatch0 / 2;
            } else if (ones == (n + 1) / 2) {
                swaps = mismatch1 / 2;
            } else {
                return -1;
            }
            return swaps;
        };
        vector<int> column0(n);
        for (int i = 0; i < n; i++) column0[i] = board[i][0];
        int rows = lineMoves(column0), cols = lineMoves(board[0]);
        if (rows < 0 || cols < 0) return -1;
        return rows + cols;
    }
};
