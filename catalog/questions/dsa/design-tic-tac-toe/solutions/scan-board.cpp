#include <vector>
using namespace std;

class TicTacToe {
    int n;
    vector<vector<int>> board;

public:
    TicTacToe(int n) : n(n), board(n, vector<int>(n, 0)) {}

    int move(int row, int col, int player) {
        board[row][col] = player;
        vector<vector<int>> lines(2 * n + 2, vector<int>(n));
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                lines[i][j] = board[i][j];
                lines[n + i][j] = board[j][i];
            }
            lines[2 * n][i] = board[i][i];
            lines[2 * n + 1][i] = board[i][n - 1 - i];
        }
        for (const auto& line : lines) {
            bool full = line[0] != 0;
            for (int x : line) full = full && x == line[0];
            if (full) return line[0];
        }
        return 0;
    }
};
