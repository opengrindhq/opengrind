#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int nthSuperUglyNumber(int n, vector<int>& primes) {
        vector<long long> ugly = {1};
        vector<int> pointer(primes.size(), 0);
        vector<long long> offer(primes.begin(), primes.end());
        while ((int)ugly.size() < n) {
            long long value = *min_element(offer.begin(), offer.end());
            ugly.push_back(value);
            // Several primes can offer the same value; each of them moves on, so the value is listed once.
            for (int j = 0; j < (int)primes.size(); j++) {
                if (offer[j] == value) {
                    pointer[j]++;
                    offer[j] = ugly[pointer[j]] * primes[j];
                }
            }
        }
        return (int)ugly[n - 1];
    }
};
