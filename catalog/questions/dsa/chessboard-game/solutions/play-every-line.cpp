#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    // true when the player about to move from (x, y) can force a win.
    bool wins(int x, int y) {
        static const int jumps[4][2] = {{-2, 1}, {-2, -1}, {1, -2}, {-1, -2}};
        vector<pair<int, int>> moves;
        for (auto& jump : jumps) {
            int dx = jump[0], dy = jump[1];
            if (x + dx >= 1 && x + dx <= 15 && y + dy >= 1 && y + dy <= 15) moves.push_back({dx, dy});
        }
        bool can_win = false;
        for (auto& [dx, dy] : moves) {
            int nx = x + dx, ny = y + dy;
            if (!wins(nx, ny)) {
                can_win = true;
                break;
            }
        }
        return can_win;
    }

public:
    vector<string> winners(vector<int>& xs, vector<int>& ys) {
        vector<string> out;
        for (size_t i = 0; i < xs.size(); i++)
            out.push_back(wins(xs[i], ys[i]) ? "First" : "Second");
        return out;
    }
};
