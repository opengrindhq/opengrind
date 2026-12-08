#include <queue>
#include <tuple>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int fewestMoves(vector<vector<int>>& grid, int battery, int vouchers) {
        int rows = grid.size(), cols = grid[0].size();
        int slots = battery + 1, spares = vouchers + 1;
        auto index = [&](int r, int c, int charge, int spare) {
            return ((r * cols + c) * slots + charge) * spares + spare;
        };
        vector<bool> seen(rows * cols * slots * spares, false);
        queue<tuple<int, int, int, int, int>> q;
        seen[index(0, 0, battery, vouchers)] = true;
        q.push({0, 0, battery, vouchers, 0});
        int dr[] = {1, -1, 0, 0}, dc[] = {0, 0, 1, -1};
        while (!q.empty()) {
            auto [r, c, charge, spare, steps] = q.front();
            q.pop();
            if (r == rows - 1 && c == cols - 1) return steps;
            if (charge == 0) continue;
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 1) continue;
                vector<pair<int, int>> options = {{charge - 1, spare}};
                if (grid[nr][nc] == 2 && spare > 0) options.push_back({battery, spare - 1});
                for (auto [nextCharge, nextSpare] : options) {
                    int id = index(nr, nc, nextCharge, nextSpare);
                    if (!seen[id]) {
                        seen[id] = true;
                        q.push({nr, nc, nextCharge, nextSpare, steps + 1});
                    }
                }
            }
        }
        return -1;
    }
};
