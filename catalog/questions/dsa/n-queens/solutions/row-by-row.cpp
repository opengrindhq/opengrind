#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> solveNQueens(int n) {
        vector<vector<string>> boards;
        vector<int> columns(n);
        vector<bool> usedCols(n), usedDiag(2 * n), usedAnti(2 * n);
        place(0, n, columns, usedCols, usedDiag, usedAnti, boards);
        return boards;
    }

private:
    void place(int row, int n, vector<int>& columns, vector<bool>& usedCols,
               vector<bool>& usedDiag, vector<bool>& usedAnti, vector<vector<string>>& boards) {
        if (row == n) {
            vector<string> board;
            for (int c : columns) {
                string line(n, '.');
                line[c] = 'Q';
                board.push_back(line);
            }
            boards.push_back(board);
            return;
        }
        for (int col = 0; col < n; col++) {
            int diag = row - col + n - 1;
            int anti = row + col;
            if (usedCols[col] || usedDiag[diag] || usedAnti[anti]) continue;
            columns[row] = col;
            usedCols[col] = usedDiag[diag] = usedAnti[anti] = true;
            place(row + 1, n, columns, usedCols, usedDiag, usedAnti, boards);
            usedCols[col] = usedDiag[diag] = usedAnti[anti] = false;
        }
    }
};
