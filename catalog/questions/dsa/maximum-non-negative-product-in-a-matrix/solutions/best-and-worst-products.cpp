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
                vector<long long> products;
                if (r > 0) {
                    products.push_back(v * best[r - 1][c]);
                    products.push_back(v * worst[r - 1][c]);
                }
                if (c > 0) {
                    products.push_back(v * best[r][c - 1]);
                    products.push_back(v * worst[r][c - 1]);
                }
                best[r][c] = *max_element(products.begin(), products.end());
                worst[r][c] = *min_element(products.begin(), products.end());
            }
        }
        long long result = best[m - 1][n - 1];
        if (result < 0) return -1;
        return (int)(result % MOD);
    }
};
