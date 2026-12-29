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
                long long same = stirling[k];       // already k bands: join any one of them
                long long fewer = stirling[k - 1];  // one band short: start a new one
                long long joined = same * k;
                long long splits = (joined + fewer) % MOD;
                stirling[k] = splits;
            }
            stirling[0] = 0;
        }

        long long total = 0;
        long long arrangements = 1;  // x * (x - 1) * ... : give each band its own stage, in order
        long long scores = 1;        // y to the power bands
        for (int bands = 1; bands <= min(n, x); bands++) {
            long long free = x - bands + 1;  // stages the earlier bands left
            arrangements = arrangements * free % MOD;
            scores = scores * y % MOD;
            long long events = stirling[bands] * arrangements % MOD * scores % MOD;
            total = (total + events) % MOD;
        }
        return (int)total;
    }
};
