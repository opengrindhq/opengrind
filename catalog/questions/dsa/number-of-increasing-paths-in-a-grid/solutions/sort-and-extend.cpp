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
        // Biggest values first, so every strictly bigger neighbour is finished before its smaller neighbour.
        sort(cells.rbegin(), cells.rend());
        int di[4] = {-1, 1, 0, 0};
        int dj[4] = {0, 0, -1, 1};
        vector<vector<long long>> ways(m, vector<long long>(n, 0));  // paths that start at each cell
        long long total = 0;
        for (auto &c : cells) {
            int v = get<0>(c), i = get<1>(c), j = get<2>(c);
            // Every increasing path that goes on into a bigger neighbour.
            long long onward = 0;
            for (int k = 0; k < 4; k++) {
                int a = i + di[k], b = j + dj[k];
                if (a >= 0 && a < m && b >= 0 && b < n && grid[a][b] > v) onward += ways[a][b];
            }
            // The cell alone, plus all of those.
            ways[i][j] = (1 + onward) % MOD;
            total = (total + ways[i][j]) % MOD;
        }
        return (int) total;
    }
};
