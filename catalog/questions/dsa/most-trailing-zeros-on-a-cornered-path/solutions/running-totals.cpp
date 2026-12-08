#include <algorithm>
#include <initializer_list>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTrailingZeros(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // Each cell packs its count of 2s above its count of 5s, so one addition adds both counts.
        const long long SHIFT = 1LL << 20;
        vector<vector<long long>> pack(m, vector<long long>(n, 0));
        vector<vector<long long>> up = pack, left = pack, down = pack, right = pack;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                long long twos = 0, fives = 0;
                int v = grid[r][c];
                while (v % 2 == 0) { v /= 2; twos++; }
                v = grid[r][c];
                while (v % 5 == 0) { v /= 5; fives++; }
                pack[r][c] = twos * SHIFT + fives;
            }
        }
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                up[r][c] = pack[r][c] + (r > 0 ? up[r - 1][c] : 0);
                left[r][c] = pack[r][c] + (c > 0 ? left[r][c - 1] : 0);
            }
        }
        for (int r = m - 1; r >= 0; r--) {
            for (int c = n - 1; c >= 0; c--) {
                down[r][c] = pack[r][c] + (r + 1 < m ? down[r + 1][c] : 0);
                right[r][c] = pack[r][c] + (c + 1 < n ? right[r][c + 1] : 0);
            }
        }
        long long best = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                for (long long vertical : {up[r][c], down[r][c]}) {
                    for (long long horizontal : {left[r][c], right[r][c]}) {
                        // Both runs include the corner cell, so take it out once.
                        long long total = vertical + horizontal - pack[r][c];
                        best = max(best, min(total / SHIFT, total % SHIFT));
                    }
                }
            }
        }
        return (int)best;
    }
};
