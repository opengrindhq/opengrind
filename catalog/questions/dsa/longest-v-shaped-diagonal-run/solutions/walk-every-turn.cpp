#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    // Directions in clockwise order on the screen: down-right, down-left, up-left, up-right.
    const int DI[4] = {1, 1, -1, -1};
    const int DJ[4] = {1, -1, -1, 1};
    // AFTER[v] is the value that must come right after v on a run.
    const int AFTER[3] = {2, 2, 0};

    // The cells of one leg: from (r, c) in one direction, for as long as the pattern holds.
    vector<pair<int, int>> walk(const vector<vector<int>>& grid, int r, int c, int way) {
        int n = grid.size(), m = grid[0].size(), dr = DI[way], dc = DJ[way];
        vector<pair<int, int>> cells = {{r, c}};
        while (r + dr >= 0 && r + dr < n && c + dc >= 0 && c + dc < m && grid[r + dr][c + dc] == AFTER[grid[r][c]]) {
            r += dr;
            c += dc;
            cells.push_back({r, c});
        }
        return cells;
    }

public:
    int lenOfVDiagonal(vector<vector<int>>& grid) {
        int best = 0;
        for (int i = 0; i < (int)grid.size(); i++) {
            for (int j = 0; j < (int)grid[0].size(); j++) {
                if (grid[i][j] != 1) continue;
                for (int k = 0; k < 4; k++) {
                    int k2 = (k + 1) % 4;
                    auto first = walk(grid, i, j, k);
                    // Turn after 1 cell, after 2 cells, and so on, up to the end of the first leg.
                    for (int size = 1; size <= (int)first.size(); size++) {
                        auto [row, col] = first[size - 1];
                        int after = (int)walk(grid, row, col, k2).size() - 1;
                        int total = size + after;
                        best = max(best, total);
                    }
                }
            }
        }
        return best;
    }
};
