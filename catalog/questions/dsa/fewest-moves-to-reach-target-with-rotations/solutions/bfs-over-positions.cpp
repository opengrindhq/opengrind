#include <array>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumMoves(vector<vector<int>>& grid) {
        int n = grid.size();
        auto isFree = [&](int r, int c) {
            return r >= 0 && r < n && c >= 0 && c < n && grid[r][c] == 0;
        };
        // A position is the snake's upper-left cell (r, c), and up: 0 when it lies flat, 1 when it stands.
        // moves[up][r][c] is the number of moves to reach that position, or -1 if it is not reached yet.
        vector<vector<vector<int>>> moves(2, vector<vector<int>>(n, vector<int>(n, -1)));
        queue<array<int, 3>> waiting;
        moves[0][0][0] = 0;
        waiting.push({0, 0, 0});
        while (!waiting.empty()) {
            auto [r, c, up] = waiting.front();
            waiting.pop();
            int count = moves[up][r][c];
            if (r == n - 1 && c == n - 2 && up == 0) return count;
            vector<array<int, 3>> options;
            if (up == 1) {
                if (isFree(r, c + 1) && isFree(r + 1, c + 1)) {
                    options.push_back({r, c + 1, 1});  // slide right
                    options.push_back({r, c, 0});      // turn flat
                }
                if (isFree(r + 2, c)) options.push_back({r + 1, c, 1});  // slide down
            } else {
                if (isFree(r, c + 2)) options.push_back({r, c + 1, 0});  // slide right
                if (isFree(r + 1, c) && isFree(r + 1, c + 1)) {
                    options.push_back({r + 1, c, 0});  // slide down
                    options.push_back({r, c, 1});      // turn upright
                }
            }
            for (auto [nr, nc, nup] : options) {
                if (moves[nup][nr][nc] < 0) {
                    moves[nup][nr][nc] = count + 1;
                    waiting.push({nr, nc, nup});
                }
            }
        }
        return -1;
    }
};
