class Solution {
public:
    int countGoodNumbers(long long n) {
        const long long MOD = 1000000007LL;
        // Even positions are 0, 2, 4, ...; there are (n + 1) / 2 of them.
        long long evenPositions = (n + 1) / 2;
        long long oddPositions = n / 2;
        return (int)(power(5, evenPositions, MOD) * power(4, oddPositions, MOD) % MOD);
    }

private:
    long long power(long long base, long long exp, long long mod) {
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
