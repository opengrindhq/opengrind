#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lenOfVDiagonal(vector<vector<int>>& grid) {
        // Directions in clockwise order on the screen: down-right, down-left, up-left, up-right.
        const int DI[4] = {1, 1, -1, -1};
        const int DJ[4] = {1, -1, -1, 1};
        int n = grid.size(), m = grid[0].size();
        auto nxt = [](int v) { return v == 2 ? 0 : 2; };
        // arrive[k][i*m+j]: longest valid run ending at (i, j) after moving in direction k from a 1.
        // leave[k][i*m+j]: longest valid run starting at (i, j) and moving in direction k.
        vector<vector<int>> arrive(4, vector<int>(n * m, 0)), leave(4, vector<int>(n * m, 0));
        for (int k = 0; k < 4; k++) {
            int di = DI[k], dj = DJ[k];
            for (int step = 0; step < n; step++) {
                int i = di == 1 ? step : n - 1 - step;
                for (int j = 0; j < m; j++) {
                    int v = grid[i][j];
                    if (v == 1) {
                        arrive[k][i * m + j] = 1;
                        continue;
                    }
                    int pi = i - di, pj = j - dj;
                    if (pi >= 0 && pi < n && pj >= 0 && pj < m && arrive[k][pi * m + pj] && v == nxt(grid[pi][pj]))
                        arrive[k][i * m + j] = arrive[k][pi * m + pj] + 1;
                }
            }
        }
        for (int k = 0; k < 4; k++) {
            int di = DI[k], dj = DJ[k];
            for (int step = 0; step < n; step++) {
                int i = di == 1 ? n - 1 - step : step;
                for (int j = 0; j < m; j++) {
                    int si = i + di, sj = j + dj;
                    if (si >= 0 && si < n && sj >= 0 && sj < m && grid[si][sj] == nxt(grid[i][j]))
                        leave[k][i * m + j] = 1 + leave[k][si * m + sj];
                    else
                        leave[k][i * m + j] = 1;
                }
            }
        }
        int ans = 0;
        for (int k = 0; k < 4; k++) {
            int k2 = (k + 1) % 4;
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < m; j++) {
                    int a = arrive[k][i * m + j];
                    if (!a) continue;
                    ans = max(ans, a);
                    int ti = i + DI[k2], tj = j + DJ[k2];
                    if (ti >= 0 && ti < n && tj >= 0 && tj < m && grid[ti][tj] == nxt(grid[i][j]))
                        ans = max(ans, a + leave[k2][ti * m + tj]);
                }
            }
        }
        return ans;
    }
};
