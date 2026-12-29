using namespace std;

class Solution {
public:
    int numPrimeArrangements(int n) {
        const long long MOD = 1000000007LL;
        int primeCount = 0;
        for (int x = 2; x <= n; x++) {
            bool prime = true;
            for (int d = 2; d * d <= x; d++) {
                if (x % d == 0) {
                    prime = false;
                    break;
                }
            }
            if (prime) primeCount++;
        }
        int otherCount = n - primeCount;
        long long result = 1;
        for (int primesLeft = 1; primesLeft <= primeCount; primesLeft++) {
            result = result * primesLeft % MOD;
        }
        for (int othersLeft = 1; othersLeft <= otherCount; othersLeft++) {
            result = result * othersLeft % MOD;
        }
        return (int)result;
    }
};
