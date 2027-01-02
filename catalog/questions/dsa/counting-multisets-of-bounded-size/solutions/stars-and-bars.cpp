class Solution {
public:
    int countMultisets(int n, int k) {
        const long long MOD = 1000000007LL;
        long long num = 1, den = 1;
        for (int i = 1; i <= k; i++) {
            int places = n + i;
            num = num * places % MOD;
            den = den * i % MOD;
        }
        long long inv = 1, base = den, e = MOD - 2;
        while (e > 0) {
            if (e & 1) inv = inv * base % MOD;
            base = base * base % MOD;
            e >>= 1;
        }
        long long total = num * inv % MOD;
        return (int)((total - 1 + MOD) % MOD);
    }
};
