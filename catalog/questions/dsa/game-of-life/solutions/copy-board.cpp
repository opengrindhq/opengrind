#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    void gameOfLife(vector<vector<int>>& board) {
        int rows = board.size(), cols = board[0].size();
        vector<vector<int>> old = board;  // every count reads this, and nothing writes to it
        for (int r = 0; r < rows; r++) {
            int top = max(r - 1, 0), bottom = min(r + 1, rows - 1);
            for (int c = 0; c < cols; c++) {
                int left = max(c - 1, 0), right = min(c + 1, cols - 1);
                int live = 0;
                for (int rr = top; rr <= bottom; rr++)
                    for (int cc = left; cc <= right; cc++)
                        if (rr != r || cc != c) live += old[rr][cc];
                int alive = old[r][c];
                if (live == 3 || (alive == 1 && live == 2)) board[r][c] = 1;
                else board[r][c] = 0;
            }
        }
    }
};
