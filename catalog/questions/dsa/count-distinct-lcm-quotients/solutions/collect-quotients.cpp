class Solution {
public:
    int countDistinctLcmQuotients(long long a) {
        if (a == 0) return 1;
        set<long long> seen;
        // gcd(x + a, a) equals gcd(x, a), so past a nothing new can appear.
        for (long long x = 1; x <= a; x++) {
            long long shared = __gcd(x, a);
            long long quotient = a / shared;  // the same as lcm(x, a) / x
            seen.insert(quotient);
        }
        return seen.size();
    }
};
