#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
    // The cells where an animal on `start` can end its turn: the same cell, or 1 to `jump` cells along one line.
    static vector<int> reach(const vector<string>& grid, int start, int jump) {
        const int dr[4] = {1, -1, 0, 0}, dc[4] = {0, 0, 1, -1};
        int rows = grid.size(), cols = grid[0].size();
        vector<int> spots = {start};
        for (int d = 0; d < 4; d++)
            for (int step = 1; step <= jump; step++) {
                int r = start / cols + dr[d] * step, c = start % cols + dc[d] * step;
                if (r < 0 || r >= rows || c < 0 || c >= cols || grid[r][c] == '#') break;
                spots.push_back(r * cols + c);
            }
        return spots;
    }

public:
    bool canMouseWin(vector<string>& grid, int catJump, int mouseJump) {
        const int UNDECIDED = 0, MOUSE_WINS = 1, CAT_WINS = 2;
        // The cell at row r, column c gets the number r * cols + c.
        int cols = grid[0].size(), cells = grid.size() * cols;
        int food = -1, mouseStart = -1, catStart = -1;
        vector<int> openCells;
        vector<vector<int>> mouseMoves(cells), catMoves(cells);
        for (int cell = 0; cell < cells; cell++) {
            char mark = grid[cell / cols][cell % cols];
            if (mark == '#') continue;
            if (mark == 'F') food = cell;
            if (mark == 'M') mouseStart = cell;
            if (mark == 'C') catStart = cell;
            openCells.push_back(cell);
            mouseMoves[cell] = reach(grid, cell, mouseJump);
            catMoves[cell] = reach(grid, cell, catJump);
        }

        // A position is turn, mouse, cat. Turn 0: the mouse moves next; turn 1: the cat moves next.
        vector<vector<vector<int>>> result(2, vector<vector<int>>(cells, vector<int>(cells, UNDECIDED)));
        auto movesLeft = result;
        vector<array<int, 3>> queue;
        for (int mouse : openCells)
            for (int cat : openCells)
                for (int turn = 0; turn < 2; turn++) {
                    movesLeft[turn][mouse][cat] = turn == 0 ? mouseMoves[mouse].size() : catMoves[cat].size();
                    if (cat == mouse || cat == food) result[turn][mouse][cat] = CAT_WINS;
                    else if (mouse == food) result[turn][mouse][cat] = MOUSE_WINS;
                    if (result[turn][mouse][cat] != UNDECIDED) queue.push_back({mouse, cat, turn});
                }

        // `queue` grows while this loop walks it: first settled, first looked at.
        for (size_t head = 0; head < queue.size(); head++) {
            auto [mouse, cat, turn] = queue[head];
            int winner = result[turn][mouse][cat];
            if (turn == 1) {
                // The mouse has just moved here from `before`, so settle the position it moved from.
                for (int before : mouseMoves[mouse]) {
                    if (result[0][before][cat] != UNDECIDED) continue;
                    movesLeft[0][before][cat]--;
                    if (winner == MOUSE_WINS || movesLeft[0][before][cat] == 0) {
                        result[0][before][cat] = winner;
                        queue.push_back({before, cat, 0});
                    }
                }
            } else {
                // The cat has just moved here from `before`, so settle the position it moved from.
                for (int before : catMoves[cat]) {
                    if (result[1][mouse][before] != UNDECIDED) continue;
                    movesLeft[1][mouse][before]--;
                    if (winner == CAT_WINS || movesLeft[1][mouse][before] == 0) {
                        result[1][mouse][before] = winner;
                        queue.push_back({mouse, before, 1});
                    }
                }
            }
        }

        // A position still undecided is one where the mouse can't force its way to the food, so the cat wins it.
        return result[0][mouseStart][catStart] == MOUSE_WINS;
    }
};
