#include <vector>
using namespace std;

class Solution {
public:
    int findPaths(int m, int n, int maxMove, int startRow, int startColumn) {
        const long long MOD = 1000000007LL;
        const int dr[4] = {1, -1, 0, 0};
        const int dc[4] = {0, 0, 1, -1};
        // paths still on the grid, counted by cell
        vector<vector<long long>> ways(m, vector<long long>(n, 0));
        ways[startRow][startColumn] = 1;
        long long out = 0;  // paths that have left the grid
        for (int move = 1; move <= maxMove; move++) {
            vector<vector<long long>> nxt(m, vector<long long>(n, 0));
            for (int r = 0; r < m; r++) {
                for (int c = 0; c < n; c++) {
                    long long w = ways[r][c];
                    if (w == 0) continue;
                    int exits = 0;
                    for (int k = 0; k < 4; k++) {
                        int nr = r + dr[k], nc = c + dc[k];
                        if (nr >= 0 && nr < m && nc >= 0 && nc < n)
                            nxt[nr][nc] = (nxt[nr][nc] + w) % MOD;
                        else
                            exits++;
                    }
                    // These paths end here, so they are counted once and dropped.
                    long long leaving = w * exits;
                    long long total = out + leaving;
                    out = total % MOD;
                }
            }
            ways = nxt;
        }
        return (int)out;
    }
};
