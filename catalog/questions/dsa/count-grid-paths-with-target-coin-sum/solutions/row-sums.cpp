#include <vector>
using namespace std;

class Solution {
public:
    int countPaths(vector<vector<int>>& grid, int k) {
        const long long MOD = 1000000007LL;
        int n = grid.size(), m = grid[0].size();
        vector<vector<long long>> prev(m, vector<long long>(k + 1, 0)), cur;
        for (int i = 0; i < n; i++) {
            cur.assign(m, vector<long long>(k + 1, 0));
            for (int j = 0; j < m; j++) {
                int c = grid[i][j];
                if (c > k) continue;
                if (i == 0 && j == 0) {
                    cur[j][c] = 1;
                    continue;
                }
                auto add = [&](const vector<long long>& src) {
                    for (int s = 0; s + c <= k; s++)
                        cur[j][s + c] = (cur[j][s + c] + src[s]) % MOD;
                };
                if (i > 0) add(prev[j]);
                if (j > 0) add(cur[j - 1]);
            }
            prev = cur;
        }
        return (int)prev[m - 1][k];
    }
};
