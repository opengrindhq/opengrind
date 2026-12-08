#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void solve(vector<vector<char>>& board) {
        int m = board.size(), n = board[0].size();
        // Mark, with a temporary symbol, every O that can reach the edge.
        vector<pair<int, int>> stack;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                bool onEdge = r == 0 || r == m - 1 || c == 0 || c == n - 1;
                if (onEdge && board[r][c] == 'O') {
                    board[r][c] = '#';
                    stack.push_back({r, c});
                }
            }
        }
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        while (!stack.empty()) {
            pair<int, int> cell = stack.back();
            stack.pop_back();
            for (int k = 0; k < 4; k++) {
                int nr = cell.first + dr[k], nc = cell.second + dc[k];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && board[nr][nc] == 'O') {
                    board[nr][nc] = '#';
                    stack.push_back({nr, nc});
                }
            }
        }
        // Unmarked O cells are enclosed; marked ones touch the edge and go back to O.
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (board[r][c] == 'O') {
                    board[r][c] = 'X';
                } else if (board[r][c] == '#') {
                    board[r][c] = 'O';
                }
            }
        }
    }
};
