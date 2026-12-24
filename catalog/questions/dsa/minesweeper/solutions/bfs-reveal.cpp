#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<char>> updateBoard(vector<vector<char>>& board, vector<int>& click) {
        const vector<pair<int, int>> OFFSETS = {{-1, -1}, {-1, 0}, {-1, 1}, {0, -1}, {0, 1}, {1, -1}, {1, 0}, {1, 1}};
        int rows = board.size(), cols = board[0].size();
        int r0 = click[0], c0 = click[1];
        if (board[r0][c0] == 'M') {
            board[r0][c0] = 'X';
            return board;
        }
        queue<pair<int, int>> queue;
        queue.push({r0, c0});
        while (!queue.empty()) {
            auto [r, c] = queue.front();
            queue.pop();
            char cell = board[r][c];
            if (cell != 'E') continue;  // already opened through another blank
            vector<pair<int, int>> around;
            for (auto [dr, dc] : OFFSETS) {
                int nr = r + dr, nc = c + dc;
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols) around.push_back({nr, nc});
            }
            int mines = 0;
            for (auto [nr, nc] : around) {
                if (board[nr][nc] == 'M') mines++;
            }
            if (mines > 0) {
                board[r][c] = (char)('0' + mines);  // a digit stops here
                continue;
            }
            board[r][c] = 'B';
            vector<pair<int, int>> joined;
            for (auto [nr, nc] : around) {
                if (board[nr][nc] == 'E') joined.push_back({nr, nc});
            }
            for (auto next : joined) queue.push(next);
        }
        return board;
    }
};
