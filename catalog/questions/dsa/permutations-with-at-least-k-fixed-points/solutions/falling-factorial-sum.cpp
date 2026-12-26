class Solution {
public:
    int countAtLeastFixed(long long n, long long k) {
        const long long MOD = 1000000007LL;
        // derangements[m]: the orders of m unfixed positions that leave none of them fixed.
        const long long derangements[5] = {1, 0, 1, 2, 9};
        long long most = n - k;  // at least k fixed means at most this many unfixed
        long long total = 0;
        for (long long m = 0; m <= most; m++) {
            long long falling = 1, fact = 1;
            for (long long i = 0; i < m; i++) {
                falling = falling * ((n - i) % MOD) % MOD;
                fact *= i + 1;
            }
            long long choose = falling * modPow(fact % MOD, MOD - 2, MOD) % MOD;
            long long orders = derangements[m];
            long long term = choose * orders;
            total = (total + term) % MOD;
        }
        return (int)total;
    }

private:
    static long long modPow(long long base, long long exp, long long mod) {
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
