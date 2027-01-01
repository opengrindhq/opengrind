#include <vector>
using namespace std;

class Solution {
public:
    int countPaths(vector<vector<int>>& grid, int k) {
        return walk(grid, k, 0, 0, grid[0][0]);
    }

private:
    static constexpr int MOD = 1000000007;

    // Paths from (i, j) to the end that finish on k. total already holds this cell's coins.
    int walk(const vector<vector<int>>& grid, int k, int i, int j, int total) {
        int n = grid.size(), m = grid[0].size();
        if (total > k) return 0;  // coins are never negative, so the total can't come back down
        if (i == n - 1 && j == m - 1) return total == k ? 1 : 0;
        long long ways = 0;
        if (j + 1 < m) ways += walk(grid, k, i, j + 1, total + grid[i][j + 1]);
        if (i + 1 < n) ways += walk(grid, k, i + 1, j, total + grid[i + 1][j]);
        return (int)(ways % MOD);
    }
};
