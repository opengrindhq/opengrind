#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numbersWithThreeDivisors(int n) {
        int limit = 0;
        while ((limit + 1) * (limit + 1) <= n) limit++;
        vector<bool> isPrime(limit + 1, true);
        vector<int> result;
        for (int p = 2; p <= limit; p++) {
            if (!isPrime[p]) continue;
            result.push_back(p * p);
            for (long long j = (long long)p * p; j <= limit; j += p) isPrime[j] = false;
        }
        return result;
    }
};
