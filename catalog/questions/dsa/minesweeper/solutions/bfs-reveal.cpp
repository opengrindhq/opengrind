#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<char>> updateBoard(vector<vector<char>>& board, vector<int>& click) {
        int m = board.size(), n = board[0].size();
        int dr[] = {-1, -1, -1, 0, 0, 1, 1, 1};
        int dc[] = {-1, 0, 1, -1, 1, -1, 0, 1};
        if (board[click[0]][click[1]] == 'M') {
            board[click[0]][click[1]] = 'X';
            return board;
        }
        queue<pair<int, int>> todo;
        todo.push({click[0], click[1]});
        while (!todo.empty()) {
            pair<int, int> cell = todo.front();
            todo.pop();
            int r = cell.first, c = cell.second;
            if (board[r][c] != 'E') continue;  // already opened through another blank
            int mines = 0;
            for (int k = 0; k < 8; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && board[nr][nc] == 'M') mines++;
            }
            if (mines > 0) {
                board[r][c] = (char)('0' + mines);
                continue;
            }
            board[r][c] = 'B';
            for (int k = 0; k < 8; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && board[nr][nc] == 'E') todo.push({nr, nc});
            }
        }
        return board;
    }
};
