#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void solve(vector<vector<char>>& board) {
        int m = board.size(), n = board[0].size();
        vector<pair<int, int>> cells;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (board[r][c] == 'O') cells.push_back({r, c});
            }
        }
        int dy[] = {1, -1, 0, 0};
        int dx[] = {0, 0, 1, -1};
        for (auto [r, c] : cells) {
            if (board[r][c] != 'O') continue;  // Captured already, with an earlier cell of its region.
            // Search the region of this cell. Reaching the edge means it is not enclosed.
            set<pair<int, int>> seen = {{r, c}};
            vector<pair<int, int>> stack = {{r, c}};
            bool touchesEdge = false;
            while (!stack.empty()) {
                auto [y, x] = stack.back();
                stack.pop_back();
                if (y == 0 || y == m - 1 || x == 0 || x == n - 1) {
                    touchesEdge = true;
                    break;
                }
                for (int k = 0; k < 4; k++) {
                    int ny = y + dy[k], nx = x + dx[k];
                    if (board[ny][nx] == 'O' && !seen.count({ny, nx})) {
                        seen.insert({ny, nx});
                        stack.push_back({ny, nx});
                    }
                }
            }
            if (!touchesEdge) {
                for (auto [y, x] : seen) board[y][x] = 'X';
            }
        }
    }
};
