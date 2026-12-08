#include <algorithm>
#include <vector>

class Solution {
public:
    int numRollsToTarget(int n, int k, int target) {
        const long long MOD = 1000000007LL;
        std::vector<long long> prev(target + 1, 0);
        prev[0] = 1;
        for (int d = 0; d < n; d++) {
            std::vector<long long> prefix(target + 2, 0);
            for (int s = 0; s <= target; s++) {
                prefix[s + 1] = (prefix[s] + prev[s]) % MOD;
            }
            std::vector<long long> cur(target + 1, 0);
            for (int s = 0; s <= target; s++) {
                int low = std::max(0, s - k);
                cur[s] = ((prefix[s] - prefix[low]) % MOD + MOD) % MOD;
            }
            prev = cur;
        }
        return (int)prev[target];
    }
};
