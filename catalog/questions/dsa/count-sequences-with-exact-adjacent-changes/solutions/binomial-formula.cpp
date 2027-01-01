class Solution {
public:
    int countSequences(int length, int values, int changes) {
        const long long MOD = 998244353;
        int later = length - 1;
        if (changes > later) return 0;
        long long top = 1, bottom = 1;
        for (int i = 0; i < changes; i++) {
            long long free = later - i; // positions the next change can still go to
            top = top * free % MOD;
            long long repeats = i + 1;
            bottom = bottom * repeats % MOD;
        }
        // Dividing by bottom, done as a multiplication because these are remainders.
        long long chosen = top * power(bottom, MOD - 2, MOD) % MOD;
        long long fills = values * power(values - 1, changes, MOD) % MOD;
        long long total = chosen * fills % MOD;
        return (int)total;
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
