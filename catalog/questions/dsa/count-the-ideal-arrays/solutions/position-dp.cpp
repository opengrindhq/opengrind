#include <vector>
using namespace std;

class Solution {
public:
    int idealArrays(int n, int maxValue) {
        const long long MOD = 1000000007LL;
        // ways[v]: ideal arrays of the current length that end at v.
        vector<long long> ways(maxValue + 1, 1);
        ways[0] = 0;
        for (int length = 2; length <= n; length++) {
            vector<long long> nxt(maxValue + 1, 0);
            for (int d = 1; d <= maxValue; d++) {
                // Any multiple of d may come next, d itself included.
                for (int m = d; m <= maxValue; m += d) nxt[m] = (nxt[m] + ways[d]) % MOD;
            }
            ways = nxt;
        }
        long long total = 0;
        for (int v = 1; v <= maxValue; v++) total = (total + ways[v]) % MOD;
        return (int)total;
    }
};
