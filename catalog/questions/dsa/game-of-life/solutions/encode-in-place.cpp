#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    void gameOfLife(vector<vector<int>>& board) {
        // The first bit keeps the old state; the second bit is the next state.
        int rows = board.size(), cols = board[0].size();
        for (int r = 0; r < rows; r++) {
            int top = max(r - 1, 0), bottom = min(r + 1, rows - 1);
            for (int c = 0; c < cols; c++) {
                int left = max(c - 1, 0), right = min(c + 1, cols - 1);
                int live = 0;
                for (int rr = top; rr <= bottom; rr++)
                    for (int cc = left; cc <= right; cc++)
                        if (rr != r || cc != c) live += board[rr][cc] & 1;
                int alive = board[r][c] & 1;
                int nextAlive = live == 3 || (alive == 1 && live == 2) ? 1 : 0;
                int both = alive + 2 * nextAlive;
                board[r][c] = both;
            }
        }
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                board[r][c] >>= 1;  // drop the old state, keep the next
    }
};
