class Solution {
public:
    int countGoodArrays(int n, int m, int k) {
        const long long MOD = 1000000007LL;
        int spots = n - 1, changes = spots - k;
        // shapes = spots! / (k! * changes!), with the division done by a modular inverse.
        long long orders = 1, repeats = 1;
        for (int placed = 2; placed <= spots; placed++) orders = orders * placed % MOD;
        for (int copy = 2; copy <= k; copy++) repeats = repeats * copy % MOD;
        for (int change = 2; change <= changes; change++) repeats = repeats * change % MOD;
        long long undo = modPow(repeats, MOD - 2, MOD);
        long long shapes = orders * undo % MOD;
        long long fills = m * modPow(m - 1, changes, MOD) % MOD;
        long long answer = shapes * fills % MOD;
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
