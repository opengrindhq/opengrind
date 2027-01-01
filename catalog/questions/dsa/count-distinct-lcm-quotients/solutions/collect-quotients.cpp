class Solution {
public:
    int countDistinctLcmQuotients(long long a) {
        if (a == 0) return 1;
        set<long long> seen;
        // gcd(x + a, a) equals gcd(x, a), so past a nothing new can appear.
        for (long long x = 1; x <= a; x++) {
            long long shared = gcdOf(x, a);
            long long quotient = a / shared;  // the same as lcm(x, a) / x
            seen.insert(quotient);
        }
        return seen.size();
    }

private:
    long long gcdOf(long long m, long long n) {
        while (n > 0) {
            long long rest = m % n;
            m = n;
            n = rest;
        }
        return m;
    }
};
