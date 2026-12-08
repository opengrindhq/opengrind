#include <vector>
using namespace std;

class Solution {
public:
    int idealArrays(int n, int maxValue) {
        const long long MOD = 1000000007LL;
        // A chain of levels + 1 values needs 2^levels <= maxValue.
        int levels = 0;
        while ((1LL << (levels + 1)) <= maxValue) levels++;
        // row[k] = C(n - 1, k), built with Pascal's rule.
        vector<long long> row(levels + 1, 0);
        row[0] = 1;
        for (int i = 0; i < n - 1; i++) {
            for (int k = levels; k >= 1; k--) row[k] = (row[k] + row[k - 1]) % MOD;
        }
        // chains[v]: rising divisor chains of the current length that end at v.
        vector<long long> chains(maxValue + 1, 1);
        chains[0] = 0;
        long long total = 0;
        for (int k = 0; k <= levels && k <= n - 1; k++) {
            long long sum = 0;
            for (int v = 1; v <= maxValue; v++) sum += chains[v];
            total = (total + row[k] * (sum % MOD)) % MOD;
            vector<long long> next(maxValue + 1, 0);
            for (int d = 1; d <= maxValue; d++) {
                if (chains[d] == 0) continue;
                for (int m = 2 * d; m <= maxValue; m += d) next[m] = (next[m] + chains[d]) % MOD;
            }
            chains = next;
        }
        return (int)total;
    }
};
