#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    static constexpr int INF = 1000000000;  // more than any path can cost

    // The smallest cost from this cell to the end, standing in grid 1 or 2, counting both cells.
    int walk(const vector<vector<int>>& grid1, const vector<vector<int>>& grid2, int switch_cost, int r, int c, int side) {
        int rows = grid1.size(), cols = grid1[0].size();
        int value = side == 1 ? grid1[r][c] : grid2[r][c];
        int total;
        if (r == rows - 1 && c == cols - 1) {
            total = value;  // the end: nothing left to add
            return total;
        }
        int other = side == 1 ? 2 : 1;
        int stay = INF, switched = INF;
        if (r + 1 < rows) {
            stay = walk(grid1, grid2, switch_cost, r + 1, c, side);
            switched = switch_cost + walk(grid1, grid2, switch_cost, r + 1, c, other);
        }
        if (c + 1 < cols) {
            stay = min(stay, walk(grid1, grid2, switch_cost, r, c + 1, side));
            switched = min(switched, switch_cost + walk(grid1, grid2, switch_cost, r, c + 1, other));
        }
        int best = min(stay, switched);
        total = value + best;
        return total;
    }

public:
    int minSwitchingPathSum(vector<vector<int>>& grid1, vector<vector<int>>& grid2, int switch_cost) {
        int answer = walk(grid1, grid2, switch_cost, 0, 0, 1);
        return answer;
    }
};
