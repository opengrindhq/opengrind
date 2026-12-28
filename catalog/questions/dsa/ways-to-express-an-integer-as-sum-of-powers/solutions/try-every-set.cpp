class Solution {
public:
    int numberOfWays(int n, int x) {
        const long long MOD = 1000000007LL;
        long long total = count(n, 1, x);
        return (int)(total % MOD);
    }

private:
    long long count(long long remaining, long long base, int x) {
        long long power = 1;
        for (int k = 0; k < x; k++) power *= base;
        if (remaining == 0) return 1;
        if (power > remaining) return 0;
        long long ways = 0;
        // Take this number's power, or take 0: leave the number out. Nothing is remembered between branches.
        for (long long taken : {power, 0LL})
            ways += count(remaining - taken, base + 1, x);
        return ways;
    }
};
