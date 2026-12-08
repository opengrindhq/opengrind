#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> primeFactors(long long n) {
        vector<long long> factors;
        for (long long d = 2; d * d <= n; d++) {
            if (n % d == 0) {
                factors.push_back(d);
                while (n % d == 0) n /= d;
            }
        }
        if (n > 1) factors.push_back(n);
        return factors;
    }
};
