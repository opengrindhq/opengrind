class Solution {
public:
    int countSequences(int length, int values, int changes) {
        const long long MOD = 998244353;
        int later = length - 1;
        if (changes > later) return 0;
        long long top = 1, bottom = 1;
        for (int i = 0; i < changes; i++) {
            top = top * (later - i) % MOD;
            bottom = bottom * (i + 1) % MOD;
        }
        long long chosen = top * power(bottom, MOD - 2, MOD) % MOD;
        long long result = chosen * (values % MOD) % MOD;
        return (int)(result * power(values - 1, changes, MOD) % MOD);
    }

private:
    static long long power(long long base, long long exp, long long mod) {
        long long result = 1;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
};
