#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countTurnPaths(int n, int m, int k) {
        const long long MOD = 1000000007LL;
        if (n == 1 && m == 1) return 1;
        int T = min(k, n + m);
        vector<vector<vector<long long>>> right(n, vector<vector<long long>>(m, vector<long long>(T + 1, 0)));
        auto down = right;
        if (m >= 2) right[0][1][0] = 1;
        if (n >= 2) down[1][0][0] = 1;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                if (i == 0 && j == 0) continue;
                for (int t = 0; t <= T; t++) {
                    if (j >= 1) {
                        right[i][j][t] += right[i][j - 1][t];
                        if (t >= 1) right[i][j][t] += down[i][j - 1][t - 1];
                    }
                    if (i >= 1) {
                        down[i][j][t] += down[i - 1][j][t];
                        if (t >= 1) down[i][j][t] += right[i - 1][j][t - 1];
                    }
                    right[i][j][t] %= MOD;
                    down[i][j][t] %= MOD;
                }
            }
        }
        long long total = 0;
        for (int t = 0; t <= T; t++) total += right[n - 1][m - 1][t] + down[n - 1][m - 1][t];
        return (int)(total % MOD);
    }
};
