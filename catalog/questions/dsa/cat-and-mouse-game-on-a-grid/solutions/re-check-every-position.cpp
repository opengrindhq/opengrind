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
        const int MOUSE_TURN = 0, CAT_TURN = 1;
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

        // won[turn][mouse][cat] is 1 once the mouse is known to win from there. At first, only when it is on the food.
        vector<vector<vector<int>>> won(2, vector<vector<int>>(cells, vector<int>(cells, 0)));
        for (int cat : openCells)
            if (food >= 0 && cat != food) won[MOUSE_TURN][food][cat] = won[CAT_TURN][food][cat] = 1;

        while (true) {
            // Go over every position that is not won yet, using only what earlier sweeps found.
            vector<array<int, 3>> found;
            for (int mouse : openCells)
                for (int cat : openCells) {
                    if (mouse == cat || mouse == food || cat == food) continue;
                    if (!won[MOUSE_TURN][mouse][cat]) {
                        // The mouse moves: one move into a won position is enough.
                        int goodMoves = 0;
                        for (int spot : mouseMoves[mouse]) goodMoves += won[CAT_TURN][spot][cat];
                        if (goodMoves > 0) found.push_back({MOUSE_TURN, mouse, cat});
                    }
                    if (!won[CAT_TURN][mouse][cat]) {
                        // The cat moves: the mouse wins only if every cat move ends in a won position.
                        int goodMoves = 0;
                        for (int spot : catMoves[cat]) goodMoves += won[MOUSE_TURN][mouse][spot];
                        if (goodMoves == (int)catMoves[cat].size()) found.push_back({CAT_TURN, mouse, cat});
                    }
                }
            if (found.empty()) break;
            for (auto& [turn, mouse, cat] : found) won[turn][mouse][cat] = 1;
        }
        return won[MOUSE_TURN][mouseStart][catStart] == 1;
    }
};
