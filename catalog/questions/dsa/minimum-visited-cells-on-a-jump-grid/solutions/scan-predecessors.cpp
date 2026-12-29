#include <algorithm>
#include <climits>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumVisitedCells(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        const int INF = INT_MAX;
        vector<vector<int>> cells(m, vector<int>(n, INF));
        cells[0][0] = 1;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (i == 0 && j == 0) continue;
                // Only cells in the same row to the left or the same column above can jump here.
                vector<pair<int, int>> sources;
                for (int k = 0; k < j; k++) if (k + grid[i][k] >= j) sources.push_back({i, k});
                for (int k = 0; k < i; k++) if (k + grid[k][j] >= i) sources.push_back({k, j});
                int before = INF;
                for (auto [r, c] : sources) before = min(before, cells[r][c]);
                if (before != INF) cells[i][j] = before + 1;
            }
        }
        return cells[m - 1][n - 1] != INF ? cells[m - 1][n - 1] : -1;
    }
};
