#include <vector>
using namespace std;

class Solution {
public:
    int nthPrime(int n) {
        const int limit = 110000;
        vector<bool> composite(limit + 1, false);
        vector<int> primes;
        for (int i = 2; i <= limit; i++) {
            if (!composite[i]) {
                primes.push_back(i);
                for (long long j = (long long)i * i; j <= limit; j += i) composite[j] = true;
            }
        }
        return primes[n - 1];
    }
};
