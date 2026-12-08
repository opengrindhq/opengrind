#include <string>
#include <vector>
using namespace std;

class Solution {
    static vector<int> reach(const vector<string>& grid, int rows, int cols, int p, int jump) {
        static const int dr[4] = {1, -1, 0, 0};
        static const int dc[4] = {0, 0, 1, -1};
        int r = p / cols, c = p % cols;
        vector<int> spots = {p};
        for (int d = 0; d < 4; d++)
            for (int step = 1; step <= jump; step++) {
                int nr = r + dr[d] * step, nc = c + dc[d] * step;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == '#') break;
                spots.push_back(nr * cols + nc);
            }
        return spots;
    }

public:
    bool canMouseWin(vector<string>& grid, int catJump, int mouseJump) {
        const int MOUSE = 1, CAT = 2;
        int rows = grid.size(), cols = grid[0].size();
        int cells = rows * cols;
        int mouse = -1, cat = -1, food = -1;
        vector<int> openCells;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++) {
                char ch = grid[r][c];
                if (ch == '#') continue;
                int p = r * cols + c;
                openCells.push_back(p);
                if (ch == 'M') mouse = p;
                else if (ch == 'C') cat = p;
                else if (ch == 'F') food = p;
            }
        vector<vector<int>> mouseMoves(cells), catMoves(cells);
        for (int p : openCells) {
            mouseMoves[p] = reach(grid, rows, cols, p, mouseJump);
            catMoves[p] = reach(grid, rows, cols, p, catJump);
        }
        int size = cells * cells * 2;
        vector<int> result(size, 0), degree(size, 0), qu;
        for (int m : openCells)
            for (int c : openCells)
                for (int turn = 0; turn < 2; turn++) {
                    int s = (m * cells + c) * 2 + turn;
                    if (c == m || c == food) { result[s] = CAT; qu.push_back(s); }
                    else if (m == food) { result[s] = MOUSE; qu.push_back(s); }
                    else degree[s] = turn == 0 ? (int)mouseMoves[m].size() : (int)catMoves[c].size();
                }
        for (size_t head = 0; head < qu.size(); head++) {
            int s = qu[head];
            int turn = s & 1;
            int pair = s >> 1;
            int m = pair / cells, c = pair % cells;
            int winner = result[s];
            if (turn == 1) {
                for (int m0 : mouseMoves[m]) {
                    int p = (m0 * cells + c) * 2;
                    if (result[p]) continue;
                    if (winner == MOUSE) { result[p] = MOUSE; qu.push_back(p); }
                    else if (--degree[p] == 0) { result[p] = CAT; qu.push_back(p); }
                }
            } else {
                for (int c0 : catMoves[c]) {
                    int p = (m * cells + c0) * 2 + 1;
                    if (result[p]) continue;
                    if (winner == CAT) { result[p] = CAT; qu.push_back(p); }
                    else if (--degree[p] == 0) { result[p] = MOUSE; qu.push_back(p); }
                }
            }
        }
        return result[(mouse * cells + cat) * 2] == MOUSE;
    }
};
