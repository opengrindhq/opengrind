#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string tictactoe(vector<vector<int>>& moves) {
        int rows[3] = {}, cols[3] = {};
        int diagonal = 0, antiDiagonal = 0;
        for (size_t i = 0; i < moves.size(); i++) {
            int row = moves[i][0], col = moves[i][1];
            char mark = (i % 2 == 0) ? 'X' : 'O';
            int step = mark == 'X' ? 1 : -1;
            rows[row] += step;
            cols[col] += step;
            if (row == col) diagonal += step;
            if (row + col == 2) antiDiagonal += step;
            if (rows[row] == 3 || cols[col] == 3 || diagonal == 3 || antiDiagonal == 3) return "A";
            if (rows[row] == -3 || cols[col] == -3 || diagonal == -3 || antiDiagonal == -3) return "B";
        }
        return moves.size() == 9 ? "Draw" : "Pending";
    }
};
