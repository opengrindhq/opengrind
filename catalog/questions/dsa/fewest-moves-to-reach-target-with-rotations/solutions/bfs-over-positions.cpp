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
        // dist[r][c][up] is the move count to reach that position, or -1 if not reached yet.
        vector<vector<array<int, 2>>> dist(n, vector<array<int, 2>>(n, {-1, -1}));
        queue<array<int, 3>> q;
        dist[0][0][0] = 0;
        q.push({0, 0, 0});
        while (!q.empty()) {
            auto [r, c, up] = q.front();
            q.pop();
            int d = dist[r][c][up];
            if (r == n - 1 && c == n - 2 && up == 0) return d;
            vector<array<int, 3>> next;
            if (up == 1) {
                if (isFree(r, c + 1) && isFree(r + 1, c + 1)) {
                    next.push_back({r, c + 1, 1});
                    next.push_back({r, c, 0});
                }
                if (isFree(r + 2, c)) next.push_back({r + 1, c, 1});
            } else {
                if (isFree(r, c + 2)) next.push_back({r, c + 1, 0});
                if (isFree(r + 1, c) && isFree(r + 1, c + 1)) {
                    next.push_back({r + 1, c, 0});
                    next.push_back({r, c, 1});
                }
            }
            for (auto& s : next) {
                if (dist[s[0]][s[1]][s[2]] < 0) {
                    dist[s[0]][s[1]][s[2]] = d + 1;
                    q.push(s);
                }
            }
        }
        return -1;
    }
};
