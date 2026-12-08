class Solution {
public:
    int nthTerm(int n, int a, int r) {
        const long long MOD = 1000000007LL;
        long long result = 1;
        long long base = r % MOD;
        long long exponent = n - 1;
        while (exponent > 0) {
            if (exponent & 1) {
                result = result * base % MOD;
            }
            base = base * base % MOD;
            exponent >>= 1;
        }
        return (int)((a % MOD) * result % MOD);
    }
};
