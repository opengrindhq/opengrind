#include <vector>
using namespace std;

class Solution {
public:
    int numRookCaptures(vector<vector<char>>& board) {
        int rows = board.size(), cols = board[0].size();
        int r0 = 0, c0 = 0;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (board[r][c] == 'R') { r0 = r; c0 = c; }
        int captures = 0;
        int dirs[4][2] = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        for (auto& d : dirs) {
            int r = r0 + d[0], c = c0 + d[1];
            while (r >= 0 && r < rows && c >= 0 && c < cols) {
                if (board[r][c] == 'p') { captures++; break; }
                if (board[r][c] == 'B') break;
                r += d[0];
                c += d[1];
            }
        }
        return captures;
    }
};
