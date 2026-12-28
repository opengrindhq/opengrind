class Solution {
public:
    int totient(int n) {
        int result = n; // the numbers still standing
        int m = n; // what is left of n to split into primes
        for (int p = 2; (long long)p * p <= m; p++) {
            if (m % p == 0) {
                while (m % p == 0) m /= p;
                int removed = result / p;
                result -= removed;
            }
        }
        if (m > 1) {
            int removed = result / m;
            result -= removed;
        }
        return result;
    }
};
