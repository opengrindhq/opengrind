#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> bestMove(vector<string>& board) {
        string cells = board[0] + board[1] + board[2];
        int bestScore = -2, bestRow = -1, bestCol = -1;  // below any real score
        for (int spot = 0; spot < 9; spot++) {
            if (cells[spot] != '_') continue;
            int row = spot / 3, col = spot % 3;
            cells[spot] = 'X';
            int score = value(cells, 'O');
            cells[spot] = '_';
            // Only a higher score replaces the best, so a tie keeps the earlier square.
            if (score > bestScore) {
                bestScore = score;
                bestRow = row;
                bestCol = col;
            }
        }
        return {bestScore, bestRow, bestCol};
    }

private:
    // The score X ends with from this board, when both players play perfectly.
    static int value(string& cells, char turn) {
        char won = winner(cells);
        if (won == 'X') return 1;
        if (won == 'O') return -1;
        bool full = true;
        int best = turn == 'X' ? -2 : 2;  // outside any real score
        for (int i = 0; i < 9; i++) {
            if (cells[i] != '_') continue;
            full = false;
            cells[i] = turn;
            int reply = value(cells, turn == 'X' ? 'O' : 'X');
            cells[i] = '_';
            best = turn == 'X' ? max(best, reply) : min(best, reply);
        }
        return full ? 0 : best;  // a full board with no line is a draw
    }

    static char winner(const string& cells) {
        static const int lines[8][3] = {{0, 1, 2}, {3, 4, 5}, {6, 7, 8}, {0, 3, 6}, {1, 4, 7}, {2, 5, 8}, {0, 4, 8}, {2, 4, 6}};
        for (const auto& line : lines) {
            char a = cells[line[0]], b = cells[line[1]], c = cells[line[2]];
            if (a != '_' && a == b && b == c) return a;
        }
        return '_';
    }
};
