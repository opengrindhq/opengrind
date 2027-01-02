#include <algorithm>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkMove(vector<vector<char>>& board, int rMove, int cMove, char color) {
        char other = color == 'W' ? 'B' : 'W';
        vector<pair<int, int>> ends;
        for (int r = 0; r < 8; r++) {
            for (int c = 0; c < 8; c++) {
                if (board[r][c] == color) ends.push_back({r, c});
            }
        }
        for (auto& [rEnd, cEnd] : ends) {
            int down = rEnd - rMove, across = cEnd - cMove;
            int far = max(abs(down), abs(across));
            bool straight = down == 0 || across == 0 || abs(down) == abs(across);
            if (!straight || far < 2) continue;
            int dr = down / far, dc = across / far;
            int gap = far - 1, filled = 0;
            for (int k = 1; k < far; k++) {
                int r = rMove + k * dr, c = cMove + k * dc;
                if (board[r][c] == other) filled++;
            }
            if (filled == gap) return true;
        }
        return false;
    }
};
