#include <vector>
using namespace std;

class Solution {
public:
    int numberOfPaths(vector<vector<int>>& grid, int k) {
        const long long MOD = 1000000007LL;
        int m = grid.size();
        int n = grid[0].size();
        long long count = 0;
        // Each entry is a cell to walk next and the sum of the route up to, but not including, it.
        vector<vector<int>> stack = {{0, 0, 0}};
        while (!stack.empty()) {
            vector<int> entry = stack.back();
            stack.pop_back();
            int i = entry[0], j = entry[1];
            int total = entry[2] + grid[i][j];
            if (i == m - 1 && j == n - 1) {
                int leftOver = total % k;
                if (leftOver == 0) count++;
                continue;
            }
            if (i + 1 < m) stack.push_back({i + 1, j, total});
            if (j + 1 < n) stack.push_back({i, j + 1, total});
        }
        return (int)(count % MOD);
    }
};
