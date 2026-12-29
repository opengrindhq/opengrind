#include <algorithm>
#include <climits>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumMoves(vector<vector<int>>& grid) {
        vector<pair<int, int>> spare;  // one entry per extra stone, at the cell it sits in
        vector<pair<int, int>> empty;  // cells with no stone
        for (int r = 0; r < 3; r++) {
            for (int c = 0; c < 3; c++) {
                for (int extra = 1; extra < grid[r][c]; extra++) spare.push_back({r, c});
                if (grid[r][c] == 0) empty.push_back({r, c});
            }
        }
        int k = (int)empty.size();
        // best[mask]: fewest moves to fill exactly the empty cells in mask, using the first few spare stones.
        vector<int> best(1 << k, INT_MAX);
        best[0] = 0;
        for (int mask = 0; mask < (1 << k); mask++) {
            if (best[mask] == INT_MAX) continue;
            int i = __builtin_popcount(mask);  // the next spare stone to place
            if (i >= (int)spare.size()) continue;
            auto [sr, sc] = spare[i];
            for (int j = 0; j < k; j++) {
                if (!((mask >> j) & 1)) {
                    auto [er, ec] = empty[j];
                    int nxt = mask | (1 << j);
                    int moves = abs(sr - er) + abs(sc - ec);
                    int total = best[mask] + moves;
                    int held = best[nxt];
                    int kept = min(held, total);
                    best[nxt] = kept;
                }
            }
        }
        return best[(1 << k) - 1];
    }
};
