#include <vector>
using namespace std;

class Solution {
public:
    bool checkMove(vector<vector<char>>& board, int rMove, int cMove, char color) {
        char other = color == 'W' ? 'B' : 'W';
        for (int dr = -1; dr <= 1; dr++) {
            for (int dc = -1; dc <= 1; dc++) {
                if (dr == 0 && dc == 0) continue;
                int r = rMove + dr, c = cMove + dc, passed = 0;
                while (r >= 0 && r < 8 && c >= 0 && c < 8 && board[r][c] == other) {
                    r += dr;
                    c += dc;
                    passed++;
                }
                if (passed > 0 && r >= 0 && r < 8 && c >= 0 && c < 8 && board[r][c] == color) return true;
            }
        }
        return false;
    }
};
