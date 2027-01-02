#include <utility>
#include <vector>
using namespace std;

class Solution {
    int rows, cols, battery;

    // The fewest moves from here to the customer, or -1 if no route gets there.
    int fly(vector<vector<int>>& grid, int r, int c, int charge, int spare) {
        if (r == rows - 1 && c == cols - 1) return 0;
        int best = -1;
        if (charge == 0) return best;
        int dr[] = {-1, 0, 1, 0}, dc[] = {0, -1, 0, 1};
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 1) continue;
            vector<pair<int, int>> options = {{charge - 1, spare}};
            if (grid[nr][nc] == 2 && spare > 0) options.push_back({battery, spare - 1});
            for (auto [nextCharge, nextSpare] : options) {
                int rest = fly(grid, nr, nc, nextCharge, nextSpare);
                if (rest >= 0 && (best < 0 || rest + 1 < best)) best = rest + 1;
            }
        }
        return best;
    }

public:
    int fewestMoves(vector<vector<int>>& grid, int battery, int vouchers) {
        rows = grid.size();
        cols = grid[0].size();
        this->battery = battery;
        int fewest = fly(grid, 0, 0, battery, vouchers);
        return fewest;
    }
};
