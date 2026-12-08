#include <climits>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumMoves(vector<vector<int>>& grid) {
        vector<pair<int, int>> spare, empty;
        for (int r = 0; r < 3; r++) {
            for (int c = 0; c < 3; c++) {
                for (int extra = 1; extra < grid[r][c]; extra++) spare.push_back({r, c});
                if (grid[r][c] == 0) empty.push_back({r, c});
            }
        }
        int k = empty.size();
        vector<int> best(1 << k, INT_MAX);
        best[0] = 0;
        for (int mask = 0; mask < (1 << k); mask++) {
            if (best[mask] == INT_MAX) continue;
            int placed = 0;
            for (int b = mask; b; b &= b - 1) placed++;
            if (placed >= (int)spare.size()) continue;
            for (int j = 0; j < k; j++) {
                if (mask & (1 << j)) continue;
                int cost = best[mask] + abs(spare[placed].first - empty[j].first) + abs(spare[placed].second - empty[j].second);
                int next = mask | (1 << j);
                if (cost < best[next]) best[next] = cost;
            }
        }
        return best[(1 << k) - 1];
    }
};
