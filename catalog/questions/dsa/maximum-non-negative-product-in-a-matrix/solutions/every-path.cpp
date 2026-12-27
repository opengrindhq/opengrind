#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    int m = 0, n = 0;
    long long best = LLONG_MIN;

    void walk(const vector<vector<int>>& grid, int r, int c, long long product) {
        // product: the numbers on this path so far, multiplied together, this cell counted.
        bool finish = r == m - 1 && c == n - 1;
        if (finish) {
            best = max(best, product);
            return;
        }
        if (r + 1 < m) walk(grid, r + 1, c, product * grid[r + 1][c]);
        if (c + 1 < n) walk(grid, r, c + 1, product * grid[r][c + 1]);
    }

public:
    int maxProductPath(vector<vector<int>>& grid) {
        m = grid.size();
        n = grid[0].size();
        best = LLONG_MIN;
        walk(grid, 0, 0, grid[0][0]);
        long long result = best < 0 ? -1 : best % 1000000007LL;
        return (int)result;
    }
};
