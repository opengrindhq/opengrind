#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int movesToChessboard(vector<vector<int>>& board) {
        int n = board.size();
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if ((board[i][j] ^ board[i][0] ^ board[0][j] ^ board[0][0]) != 0) return -1;
        auto lineMoves = [n](const vector<int>& values) {
            int ones = 0, mismatch0 = 0;
            for (int i = 0; i < n; i++) {
                ones += values[i];
                if (values[i] != i % 2) mismatch0++;
            }
            if (n % 2 == 0) {
                if (ones != n / 2) return -1;
                return min(mismatch0, n - mismatch0) / 2;
            }
            if (ones == n / 2) return mismatch0 / 2;
            if (ones == (n + 1) / 2) return (n - mismatch0) / 2;
            return -1;
        };
        vector<int> column0(n);
        for (int i = 0; i < n; i++) column0[i] = board[i][0];
        int rows = lineMoves(column0), cols = lineMoves(board[0]);
        if (rows < 0 || cols < 0) return -1;
        return rows + cols;
    }
};
