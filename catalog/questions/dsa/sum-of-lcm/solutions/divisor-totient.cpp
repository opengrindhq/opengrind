#include <vector>
using namespace std;

class Solution {
public:
    long long sumOfLcm(int n) {
        long long total = 0;
        for (long long d = 1; d * d <= n; d++) {
            if (n % d == 0) {
                total += coprimeSum(d);
                if (d * d != n) total += coprimeSum(n / d);
            }
        }
        return total * n;
    }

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

    long long coprimeSum(long long m) {
        if (m == 1) return 1;
        return m * totient(m) / 2;
    }
};
