#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string tictactoe(vector<vector<int>>& moves) {
        char board[3][3] = {};
        for (size_t i = 0; i < moves.size(); i++) {
            int row = moves[i][0], col = moves[i][1];
            char mark = (i % 2 == 0) ? 'X' : 'O';
            board[row][col] = mark;
            bool rowWin = board[row][0] == mark && board[row][1] == mark && board[row][2] == mark;
            bool colWin = board[0][col] == mark && board[1][col] == mark && board[2][col] == mark;
            bool mainWin = row == col && board[0][0] == mark && board[1][1] == mark && board[2][2] == mark;
            bool antiWin = row + col == 2 && board[0][2] == mark && board[1][1] == mark && board[2][0] == mark;
            if (rowWin || colWin || mainWin || antiWin) return mark == 'X' ? "A" : "B";
        }
        return moves.size() == 9 ? "Draw" : "Pending";
    }
};
