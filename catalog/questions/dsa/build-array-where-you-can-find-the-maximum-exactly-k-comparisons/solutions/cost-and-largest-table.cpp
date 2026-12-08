#include <vector>
using namespace std;

class Solution {
public:
    int numOfArrays(int n, int m, int k) {
        const long long MOD = 1000000007LL;
        // ways[c][v]: arrays built so far with c raises whose largest value is v.
        vector<vector<long long>> ways(k + 1, vector<long long>(m + 1, 0));
        ways[0][0] = 1;
        for (int step = 0; step < n; step++) {
            vector<vector<long long>> nxt(k + 1, vector<long long>(m + 1, 0));
            for (int c = 0; c <= k; c++) {
                long long below = 0;
                for (int v = 1; v <= m; v++) {
                    if (c > 0) below = (below + ways[c - 1][v - 1]) % MOD;
                    nxt[c][v] = ((long long)v * ways[c][v] + below) % MOD;
                }
            }
            ways = nxt;
        }
        long long total = 0;
        for (int v = 1; v <= m; v++) total = (total + ways[k][v]) % MOD;
        return (int)total;
    }
};
