class Solution {
public:
    int valueAfterKSeconds(int n, int k) {
        const long long MOD = 1000000007LL;
        long long result = 1;
        for (long long i = 1; i <= k; i++) {
            long long places = n - 1 + i;
            // Inverse of i modulo MOD, by fast exponentiation (MOD is prime).
            long long inverse = 1;
            long long base = i;
            long long exponent = MOD - 2;
            while (exponent > 0) {
                if (exponent & 1) inverse = inverse * base % MOD;
                base = base * base % MOD;
                exponent >>= 1;
            }
            result = result * places % MOD * inverse % MOD;
        }
        return (int)result;
    }
};
