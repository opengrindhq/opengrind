#include <vector>
using namespace std;

class Solution {
public:
    bool isValidSudoku(vector<vector<char>>& board) {
        for (int r = 0; r < 9; r++) {
            for (int c = 0; c < 9; c++) {
                char value = board[r][c];
                if (value == '.') continue;
                int rowHits = 0, colHits = 0, boxHits = 0;
                int top = 3 * (r / 3), left = 3 * (c / 3);
                for (int k = 0; k < 9; k++) {
                    if (board[r][k] == value) rowHits++;
                    if (board[k][c] == value) colHits++;
                    if (board[top + k / 3][left + k % 3] == value) boxHits++;
                }
                if (rowHits > 1 || colHits > 1 || boxHits > 1) return false;
            }
        }
        return true;
    }
};
