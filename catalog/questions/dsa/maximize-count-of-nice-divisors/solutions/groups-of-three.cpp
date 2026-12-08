using namespace std;

class Solution {
public:
    int maxNiceDivisors(int primeFactors) {
        const long long mod = 1000000007LL;
        long long k = primeFactors;
        if (k <= 3) return (int)k;
        // The exponent for the groups of threes, and the factor from a leftover one or two.
        long long e, factor;
        if (k % 3 == 0) {
            e = k / 3;
            factor = 1;
        } else if (k % 3 == 1) {
            e = (k - 4) / 3;
            factor = 4;
        } else {
            e = k / 3;
            factor = 2;
        }
        long long result = 1, base = 3;
        while (e > 0) {
            if (e & 1) result = result * base % mod;
            base = base * base % mod;
            e >>= 1;
        }
        return (int)(factor * result % mod);
    }
};
