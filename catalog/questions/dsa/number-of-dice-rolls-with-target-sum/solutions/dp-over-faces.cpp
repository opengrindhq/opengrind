#include <algorithm>
#include <vector>

class Solution {
public:
    int numRollsToTarget(int n, int k, int target) {
        const long long MOD = 1000000007LL;
        // table[d][s] is the number of ways d dice can show a total of s.
        std::vector<std::vector<long long>> table(n + 1, std::vector<long long>(target + 1, 0));
        table[0][0] = 1;
        for (int d = 1; d <= n; d++) {
            const std::vector<long long>& before = table[d - 1];
            for (int s = 0; s <= target; s++) {
                // The last die shows a face from 1 to top: no more than k, and no more than the total itself.
                int top = std::min(k, s);
                long long total = 0;
                for (int face = 1; face <= top; face++) {
                    total += before[s - face];
                }
                table[d][s] = total % MOD;
            }
        }
        return (int)table[n][target];
    }
};
