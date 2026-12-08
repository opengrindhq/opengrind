#include <vector>
using namespace std;

class Solution {
public:
    int countBattleships(vector<vector<char>>& board) {
        int count = 0;
        for (int r = 0; r < (int)board.size(); r++) {
            for (int c = 0; c < (int)board[r].size(); c++) {
                if (board[r][c] != 'X') continue;
                bool aboveIsShip = r > 0 && board[r - 1][c] == 'X';
                bool leftIsShip = c > 0 && board[r][c - 1] == 'X';
                if (!aboveIsShip && !leftIsShip) count++;
            }
        }
        return count;
    }
};
