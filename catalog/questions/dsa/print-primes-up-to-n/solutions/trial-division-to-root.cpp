#include <vector>
using namespace std;

class Solution {
public:
    vector<int> primesUpTo(int n) {
        vector<int> primes;
        for (int k = 2; k <= n; k++) {
            int d = 2;
            while (d * d <= k && k % d != 0) d++;
            bool isPrime = d * d > k;
            if (isPrime) primes.push_back(k);
        }
        return primes;
    }
};
