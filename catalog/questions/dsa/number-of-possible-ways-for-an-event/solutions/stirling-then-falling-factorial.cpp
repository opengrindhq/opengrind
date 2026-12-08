#include <algorithm>
#include <vector>
using namespace std;

const long long MOD = 1000000007LL;

class Solution {
public:
    int numberOfWays(int n, int x, int y) {
        // stirling[k]: ways to split the performers so far into exactly k non-empty bands.
        vector<long long> stirling(n + 1, 0);
        stirling[0] = 1;
        for (int i = 1; i <= n; i++) {
            // Descending k keeps stirling[k - 1] at its value from before this performer.
            for (int k = i; k >= 1; k--) {
                stirling[k] = (k * stirling[k] + stirling[k - 1]) % MOD;
            }
            stirling[0] = 0;
        }

        long long total = 0, arrangements = 1, scores = 1;
        for (int k = 1; k <= min(n, x); k++) {
            arrangements = arrangements * (x - k + 1) % MOD;
            scores = scores * y % MOD;
            total = (total + stirling[k] * arrangements % MOD * scores) % MOD;
        }
        return (int)total;
    }
};
