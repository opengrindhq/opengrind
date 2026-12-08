#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numWays(int steps, int arrLen) {
        const long long MOD = 1000000007LL;
        int cells = min(arrLen, steps / 2 + 1);
        vector<long long> ways(cells, 0);
        ways[0] = 1;
        for (int s = 0; s < steps; s++) {
            vector<long long> nxt(cells, 0);
            for (int pos = 0; pos < cells; pos++) {
                long long c = ways[pos];
                if (c == 0) continue;
                nxt[pos] = (nxt[pos] + c) % MOD;
                if (pos > 0) nxt[pos - 1] = (nxt[pos - 1] + c) % MOD;
                if (pos + 1 < cells) nxt[pos + 1] = (nxt[pos + 1] + c) % MOD;
            }
            ways = nxt;
        }
        return (int)ways[0];
    }
};
