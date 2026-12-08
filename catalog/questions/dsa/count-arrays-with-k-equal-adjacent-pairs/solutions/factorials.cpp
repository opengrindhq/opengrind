class Solution {
public:
    int countGoodArrays(int n, int m, int k) {
        const long long MOD = 1000000007LL;
        long long top = 1, bottom = 1;
        for (int i = 2; i < n; i++) top = top * i % MOD;
        for (int i = 2; i <= k; i++) bottom = bottom * i % MOD;
        for (int i = 2; i <= n - 1 - k; i++) bottom = bottom * i % MOD;
        long long ways = top * modPow(bottom, MOD - 2, MOD) % MOD;
        long long answer = ways * m % MOD * modPow(m - 1, n - 1 - k, MOD) % MOD;
        return (int)answer;
    }

private:
    static long long modPow(long long base, long long exp, long long mod) {
        long long result = 1 % mod;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
};
