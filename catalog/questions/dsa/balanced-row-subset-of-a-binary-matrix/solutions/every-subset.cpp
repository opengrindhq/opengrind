#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> balancedRowSubset(vector<vector<int>>& grid) {
        int m = grid.size();
        int n = grid[0].size();
        // One bit for each row. Trying all sets of 62 rows would take years, so later rows are never reached.
        int reach = min(m, 62);
        for (long long subset = 1; subset < (1LL << reach); subset++) {
            vector<int> rows;
            for (int i = 0; i < reach; i++)
                if (subset >> i & 1) rows.push_back(i);
            int limit = rows.size() / 2;
            vector<int> sums(n, 0);
            for (int i : rows)
                for (int j = 0; j < n; j++) sums[j] += grid[i][j];
            int most = *max_element(sums.begin(), sums.end());
            if (most <= limit) return rows;
        }
        return {};
    }
};
