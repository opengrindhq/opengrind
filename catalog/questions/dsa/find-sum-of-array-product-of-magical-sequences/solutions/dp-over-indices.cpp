#include <vector>
using namespace std;

class Solution {
public:
    int magicalProductSum(int m, int k, vector<int>& nums) {
        const long long MOD = 1000000007LL;
        auto power = [&](long long base, long long exp) {
            long long r = 1;
            base %= MOD;
            while (exp > 0) {
                if (exp & 1) r = r * base % MOD;
                base = base * base % MOD;
                exp >>= 1;
            }
            return r;
        };
        vector<long long> fact(m + 1, 1);
        for (int i = 1; i <= m; i++) fact[i] = fact[i - 1] * i % MOD;
        typedef vector<vector<vector<long long>>> Table;
        // dp[picked][carry][bits]
        Table dp(m + 1, vector<vector<long long>>(m + 1, vector<long long>(k + 1, 0)));
        dp[0][0][0] = 1;
        for (int value : nums) {
            vector<long long> weight(m + 1);
            for (int c = 0; c <= m; c++) weight[c] = power(value, c) * power(fact[c], MOD - 2) % MOD;
            Table nxt(m + 1, vector<vector<long long>>(m + 1, vector<long long>(k + 1, 0)));
            for (int picked = 0; picked <= m; picked++)
                for (int carry = 0; carry <= m; carry++)
                    for (int bits = 0; bits <= k; bits++) {
                        long long w = dp[picked][carry][bits];
                        if (w == 0) continue;
                        for (int c = 0; picked + c <= m; c++) {
                            int total = carry + c;
                            int newBits = bits + (total & 1);
                            if (newBits > k) continue;
                            long long &cell = nxt[picked + c][total >> 1][newBits];
                            cell = (cell + w * weight[c]) % MOD;
                        }
                    }
            dp = nxt;
        }
        long long result = 0;
        for (int carry = 0; carry <= m; carry++)
            for (int bits = 0; bits <= k; bits++)
                if (bits + __builtin_popcount(carry) == k)
                    result = (result + dp[m][carry][bits]) % MOD;
        return (int)(result * fact[m] % MOD);
    }
};
