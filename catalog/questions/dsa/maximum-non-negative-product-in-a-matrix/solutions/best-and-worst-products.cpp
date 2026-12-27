#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProductPath(vector<vector<int>>& grid) {
        const long long MOD = 1000000007LL;
        int m = grid.size(), n = grid[0].size();
        // best and worst: the largest and the smallest product of any path that reaches each cell.
        vector<vector<long long>> best(m, vector<long long>(n, 0)), worst(m, vector<long long>(n, 0));
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                long long v = grid[r][c];
                if (r == 0 && c == 0) {
                    best[r][c] = worst[r][c] = v;
                    continue;
                }
                // A negative number swaps the order, so the largest product can come from the smallest one before it.
                vector<long long> above, left;
                if (r > 0) above = {best[r - 1][c], worst[r - 1][c]};
                if (c > 0) left = {best[r][c - 1], worst[r][c - 1]};
                vector<long long> from_above, from_left;
                for (long long x : above) from_above.push_back(x * v);
                for (long long x : left) from_left.push_back(x * v);
                vector<long long> products = from_above;
                products.insert(products.end(), from_left.begin(), from_left.end());
                best[r][c] = *max_element(products.begin(), products.end());
                worst[r][c] = *min_element(products.begin(), products.end());
            }
        }
        long long result = best[m - 1][n - 1];
        if (result < 0) return -1;
        return (int)(result % MOD);
    }
};
