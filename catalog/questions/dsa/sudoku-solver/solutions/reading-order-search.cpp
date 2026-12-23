#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    vector<pair<int, int>> blanks;

    bool fill(vector<vector<char>>& board, size_t k) {
        if (k == blanks.size()) return true;
        int r = blanks[k].first, c = blanks[k].second;
        int top = 3 * (r / 3), left = 3 * (c / 3);  // the corner of its box
        set<char> used;
        for (int i = 0; i < 9; i++) {
            used.insert(board[r][i]);
            used.insert(board[i][c]);
            used.insert(board[top + i / 3][left + i % 3]);
        }
        vector<char> options;
        for (char d = '1'; d <= '9'; d++)
            if (!used.count(d)) options.push_back(d);
        for (char d : options) {
            board[r][c] = d;
            if (fill(board, k + 1)) return true;
        }
        // Every digit that fits here has failed: leave it blank and go back.
        board[r][c] = '.';
        return false;
    }

public:
    void solveSudoku(vector<vector<char>>& board) {
        blanks.clear();
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (board[r][c] == '.') blanks.push_back({r, c});
        fill(board, 0);
    }
};
