#include <vector>
using namespace std;

class Solution {
public:
    int numOfArrays(int n, int m, int k) {
        const long long MOD = 1000000007LL;
        // ways[c][v]: arrays built so far with c raises whose largest value is v.
        vector<vector<long long>> ways(k + 1, vector<long long>(m + 1, 0));
        ways[0][0] = 1;  // the empty array: the running best is 0
        for (int length = 1; length <= n; length++) {
            vector<vector<long long>> before = ways;
            ways.assign(k + 1, vector<long long>(m + 1, 0));
            for (int c = 0; c <= k; c++) {
                vector<long long> keep(m + 1, 0);  // the new value is at most v, and v was already the best
                vector<long long> rise(m + 1, 0);  // the new value is v, and it beats a smaller best
                for (int v = 1; v <= m; v++) {
                    keep[v] = v * before[c][v] % MOD;
                    if (c > 0) rise[v] = (rise[v - 1] + before[c - 1][v - 1]) % MOD;
                    ways[c][v] = (keep[v] + rise[v]) % MOD;
                }
            }
        }
        long long total = 0;
        for (int v = 1; v <= m; v++) total = (total + ways[k][v]) % MOD;
        return (int)total;
    }
};
