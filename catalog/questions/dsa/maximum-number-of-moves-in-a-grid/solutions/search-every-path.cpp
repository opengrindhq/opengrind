#include <algorithm>
#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    int maxMoves(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        int best = 0;
        for (int start = 0; start < rows; start++) {
            vector<array<int, 3>> stack = {{start, 0, 0}};  // (row, column, steps so far)
            while (!stack.empty()) {
                auto [r, c, steps] = stack.back();
                stack.pop_back();
                int here = grid[r][c];
                best = max(best, steps);
                if (c + 1 == cols) continue;
                for (int nr = r - 1; nr <= r + 1; nr++) {
                    if (nr >= 0 && nr < rows && grid[nr][c + 1] > here) {
                        stack.push_back({nr, c + 1, steps + 1});
                    }
                }
            }
        }
        return best;
    }
};
