import java.util.HashSet;
import java.util.Set;

class Solution {
    public int countDistinctLcmQuotients(long a) {
        if (a == 0) return 1;
        Set<Long> seen = new HashSet<>();
        // gcd(x + a, a) equals gcd(x, a), so past a nothing new can appear.
        for (long x = 1; x <= a; x++) {
            long shared = gcd(x, a);
            long quotient = a / shared;  // the same as lcm(x, a) / x
            seen.add(quotient);
        }
        return seen.size();
    }

    private long gcd(long m, long n) {
        while (n > 0) {
            long rest = m % n;
            m = n;
            n = rest;
        }
        return m;
    }
}
