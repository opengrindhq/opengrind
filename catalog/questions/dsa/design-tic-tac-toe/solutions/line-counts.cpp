#include <vector>
using namespace std;

class TicTacToe {
    int n;
    vector<int> rows[3], cols[3];
    int diag[3] = {0, 0, 0};
    int anti[3] = {0, 0, 0};

public:
    TicTacToe(int n) : n(n) {
        for (int p = 1; p <= 2; p++) {
            rows[p].assign(n, 0);
            cols[p].assign(n, 0);
        }
    }

    int move(int row, int col, int player) {
        rows[player][row]++;
        cols[player][col]++;
        if (row == col) diag[player]++;
        if (row + col == n - 1) anti[player]++;
        if (rows[player][row] == n || cols[player][col] == n || diag[player] == n || anti[player] == n) {
            return player;
        }
        return 0;
    }
};
