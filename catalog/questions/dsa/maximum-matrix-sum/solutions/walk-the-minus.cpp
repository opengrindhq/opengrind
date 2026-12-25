#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxMatrixSum(vector<vector<int>>& matrix) {
        int n = matrix.size();
        vector<vector<int>> grid = matrix;
        // One path through every cell: along a row, down, and back along the next. Each cell touches the next one.
        vector<pair<int, int>> path;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                path.push_back({i, i % 2 == 0 ? j : n - 1 - j});
            }
        }

        // Walk the path and push every minus sign ahead of us. Two that meet cancel out.
        int r = path[0].first, c = path[0].second;
        for (int k = 1; k < (int)path.size(); k++) {
            int nextR = path[k].first, nextC = path[k].second;
            int here = grid[r][c];
            int ahead = grid[nextR][nextC];
            if (here < 0) {
                grid[r][c] = -here;
                grid[nextR][nextC] = -ahead;
            }
            r = nextR;
            c = nextC;
        }

        long long total = 0;
        for (const auto& row : grid) {
            for (int x : row) {
                total += x;
            }
        }
        if (grid[r][c] >= 0) {
            return total;
        }

        // One minus sign is left, on the last cell. Carry it back over every cell, and write down the total on each.
        vector<vector<long long>> totals(n, vector<long long>(n, 0));
        totals[r][c] = total;
        long long best = total;
        for (int k = (int)path.size() - 1; k > 0; k--) {
            int fromR = path[k].first, fromC = path[k].second;
            int toR = path[k - 1].first, toC = path[k - 1].second;
            int here = grid[fromR][fromC];
            int ahead = grid[toR][toC];
            grid[fromR][fromC] = -here;
            grid[toR][toC] = -ahead;
            total -= 2LL * (here + ahead);
            totals[toR][toC] = total;
            best = max(best, total);
        }
        return best;
    }
};
