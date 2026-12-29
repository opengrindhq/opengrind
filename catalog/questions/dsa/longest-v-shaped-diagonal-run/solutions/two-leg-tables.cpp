#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lenOfVDiagonal(vector<vector<int>>& grid) {
        // Directions in clockwise order on the screen: down-right, down-left, up-left, up-right.
        const int DI[4] = {1, 1, -1, -1};
        const int DJ[4] = {1, -1, -1, 1};
        // AFTER[v] is the value that must come right after v on a run.
        const int AFTER[3] = {2, 2, 0};
        int n = grid.size(), m = grid[0].size();
        // arrive[k][i][j]: longest valid run that ends at (i, j), having moved in direction k from a 1. 0 if none does.
        // leave[k][i][j]: longest stretch that starts at (i, j), moves in direction k and keeps the pattern.
        vector<vector<vector<int>>> arrive(4, vector<vector<int>>(n, vector<int>(m, 0)));
        vector<vector<vector<int>>> leave(4, vector<vector<int>>(n, vector<int>(m, 0)));
        for (int k = 0; k < 4; k++) {
            int di = DI[k], dj = DJ[k];
            auto& came = arrive[k];
            // The cell behind (i, j) must be counted first.
            for (int i = di == 1 ? 0 : n - 1; i >= 0 && i < n; i += di) {
                int pi = i - di;
                for (int j = 0; j < m; j++) {
                    int pj = j - dj;
                    if (grid[i][j] == 1)
                        came[i][j] = 1;
                    else if (pi >= 0 && pi < n && pj >= 0 && pj < m && came[pi][pj] && grid[i][j] == AFTER[grid[pi][pj]])
                        came[i][j] = came[pi][pj] + 1;
                }
            }
        }
        for (int way = 0; way < 4; way++) {
            int di = DI[way], dj = DJ[way];
            auto& goes = leave[way];
            // The cell ahead of (i, j) must be counted first.
            for (int i = di == 1 ? n - 1 : 0; i >= 0 && i < n; i -= di) {
                int si = i + di;
                for (int j = 0; j < m; j++) {
                    int sj = j + dj;
                    goes[i][j] = 1;
                    if (si >= 0 && si < n && sj >= 0 && sj < m && grid[si][sj] == AFTER[grid[i][j]])
                        goes[i][j] = 1 + goes[si][sj];
                }
            }
        }
        int best = 0;
        for (int k1 = 0; k1 < 4; k1++) {
            int k2 = (k1 + 1) % 4;
            int di = DI[k2], dj = DJ[k2];
            // joined[i][j]: the longest run that arrives at (i, j) in direction k1 and turns there.
            vector<vector<int>> joined(n, vector<int>(m, 0));
            for (int i = 0; i < n; i++) {
                int ti = i + di;
                for (int j = 0; j < m; j++) {
                    if (arrive[k1][i][j]) {
                        int tj = j + dj;
                        joined[i][j] = arrive[k1][i][j];
                        if (ti >= 0 && ti < n && tj >= 0 && tj < m && grid[ti][tj] == AFTER[grid[i][j]])
                            joined[i][j] += leave[k2][ti][tj];
                        best = max(best, joined[i][j]);
                    }
                }
            }
        }
        return best;
    }
};
