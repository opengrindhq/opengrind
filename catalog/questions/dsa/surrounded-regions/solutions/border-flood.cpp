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
        int dy[] = {1, -1, 0, 0};
        int dx[] = {0, 0, 1, -1};
        while (!stack.empty()) {
            auto [y, x] = stack.back();
            stack.pop_back();
            // An O on one of its four sides with no mark yet can reach the edge through this cell.
            for (int k = 0; k < 4; k++) {
                int ny = y + dy[k], nx = x + dx[k];
                if (ny >= 0 && ny < m && nx >= 0 && nx < n && board[ny][nx] == 'O') {
                    board[ny][nx] = '#';
                    stack.push_back({ny, nx});
                }
            }
        }
        // Unmarked O cells are enclosed; marked ones can reach the edge and go back to O.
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
