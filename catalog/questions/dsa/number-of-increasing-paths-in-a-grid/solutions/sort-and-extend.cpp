#include <algorithm>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int countPaths(vector<vector<int>>& grid) {
        const long long MOD = 1000000007LL;
        int m = grid.size(), n = grid[0].size();
        vector<tuple<int, int, int>> cells;
        cells.reserve(m * n);
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) cells.emplace_back(grid[i][j], i, j);
        }
        sort(cells.rbegin(), cells.rend());
        int di[4] = {-1, 1, 0, 0};
        int dj[4] = {0, 0, -1, 1};
        vector<vector<long long>> ways(m, vector<long long>(n, 0));
        long long total = 0;
        for (auto &c : cells) {
            int v = get<0>(c), i = get<1>(c), j = get<2>(c);
            long long count = 1;
            for (int k = 0; k < 4; k++) {
                int ni = i + di[k], nj = j + dj[k];
                if (ni >= 0 && ni < m && nj >= 0 && nj < n && grid[ni][nj] > v) count += ways[ni][nj];
            }
            ways[i][j] = count % MOD;
            total = (total + ways[i][j]) % MOD;
        }
        return (int) total;
    }
};
