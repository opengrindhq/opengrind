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
        long long result = 1;
        for (int i = 1; i <= primeCount; i++) result = result * i % MOD;
        for (int i = 1; i <= n - primeCount; i++) result = result * i % MOD;
        return (int)result;
    }
};
