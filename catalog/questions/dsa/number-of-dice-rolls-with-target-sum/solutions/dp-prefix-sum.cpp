#include <algorithm>
#include <vector>

class Solution {
public:
    int numRollsToTarget(int n, int k, int target) {
        const long long MOD = 1000000007LL;
        // cur[s] is the number of ways the dice so far can show a total of s. With no dice, only 0 is possible.
        std::vector<long long> cur(target + 1, 0);
        cur[0] = 1;
        for (int d = 1; d <= n; d++) {
            std::vector<long long> prev = cur;
            // prefix[i] is the sum of the first i entries of prev.
            std::vector<long long> prefix(target + 2, 0);
            for (int s = 0; s <= target; s++) {
                prefix[s + 1] = (prefix[s] + prev[s]) % MOD;
            }
            for (int s = 0; s <= target; s++) {
                // The last die shows 1 to k, so the dice before it made a total from low to s - 1.
                int low = std::max(0, s - k);
                cur[s] = (prefix[s] - prefix[low] + MOD) % MOD;
            }
        }
        return (int)cur[target];
    }
};
