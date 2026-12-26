#include <vector>
using namespace std;

class Solution {
public:
    long long sumOfLcm(int n) {
        long long total = 0;
        for (long long d = 1; d * d <= n; d++) {
            long long remainder = n % d;
            if (remainder == 0) {
                // d divides n, and so does its partner n / d. Add the group sum of each.
                long long other = n / d;
                long long dSum = coprimeSum(d);
                total += dSum;
                if (d * d != n) {
                    long long otherSum = coprimeSum(other);
                    total += otherSum;
                }
            }
        }
        return total * n;
    }

    // How many numbers from 1 to m share no factor above 1 with m.
    long long totient(long long m) {
        long long result = m;
        for (long long p = 2; p * p <= m; p++) {
            if (m % p == 0) {
                while (m % p == 0) m /= p;
                result -= result / p;
            }
        }
        if (m > 1) result -= result / m;
        return result;
    }

    // The group sum of m: the numbers from 1 to m that share no factor above 1 with m, added up.
    long long coprimeSum(long long m) {
        if (m == 1) return 1;
        return m * totient(m) / 2;
    }
};
