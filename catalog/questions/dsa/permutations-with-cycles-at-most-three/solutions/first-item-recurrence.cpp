#include <vector>
using namespace std;

class Solution {
public:
    int countPermutations(int n) {
        const long long MOD = 1000000007LL;
        vector<long long> dp(n + 1, 0);
        dp[0] = 1;
        for (int i = 1; i <= n; i++) {
            long long total = dp[i - 1];
            if (i >= 2) total = (total + (long long)(i - 1) * dp[i - 2]) % MOD;
            if (i >= 3) {
                long long coef = ((long long)(i - 1) * (i - 2)) % MOD;
                total = (total + coef * dp[i - 3]) % MOD;
            }
            dp[i] = total;
        }
        return (int)dp[n];
    }
};
