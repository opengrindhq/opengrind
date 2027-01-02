#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    int n = 0;
    int unreachable = 0;
    int best = 0;

    bool isFree(const vector<vector<int>>& grid, int r, int c) {
        return r >= 0 && r < n && c >= 0 && c < n && grid[r][c] == 0;
    }

    // Follow every route on from here. `move` is how the snake got here, after `count` moves.
    void follow(const vector<vector<int>>& grid, int r, int c, const string& pose, const string& move, int count) {
        if (r == n - 1 && c == n - 2) {
            int length = count;  // only a flat snake fits here: this is the goal
            best = min(best, length);
            return;
        }
        bool tip, pair;
        if (pose == "flat") {
            tip = isFree(grid, r, c + 2);                               // the cell a slide right needs
            pair = isFree(grid, r + 1, c) && isFree(grid, r + 1, c + 1);  // the cells a slide down or a turn needs
        } else {
            tip = isFree(grid, r + 2, c);                               // the cell a slide down needs
            pair = isFree(grid, r, c + 1) && isFree(grid, r + 1, c + 1);  // the cells a slide right or a turn needs
        }
        if (!tip && !pair) return;  // stuck
        if (pose == "flat") {
            if (tip) follow(grid, r, c + 1, "flat", "right", count + 1);
            if (pair) follow(grid, r + 1, c, "flat", "down", count + 1);
        } else {
            if (pair) follow(grid, r, c + 1, "up", "right", count + 1);
            if (tip) follow(grid, r + 1, c, "up", "down", count + 1);
        }
        // turning straight back wastes two moves
        if (pair && move != "turn") follow(grid, r, c, pose == "flat" ? "up" : "flat", "turn", count + 1);
    }

public:
    int minimumMoves(vector<vector<int>>& grid) {
        n = grid.size();
        unreachable = 2 * n * n + 1;  // more moves than there are positions
        best = unreachable;
        follow(grid, 0, 0, "flat", "start", 0);
        return best == unreachable ? -1 : best;
    }
};
