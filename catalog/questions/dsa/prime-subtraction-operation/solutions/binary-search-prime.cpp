#include <vector>
#include <algorithm>

using namespace std;

class Solution {
public:
    bool primeSubOperation(vector<int>& nums) {
        const int MAX = 1000;
        vector<bool> isPrime(MAX + 1, true);
        isPrime[0] = isPrime[1] = false;
        for (int i = 2; i * i <= MAX; i++) {
            if (isPrime[i]) {
                for (int j = i * i; j <= MAX; j += i) {
                    isPrime[j] = false;
                }
            }
        }
        vector<int> primes;
        for (int i = 2; i <= MAX; i++) {
            if (isPrime[i]) primes.push_back(i);
        }

        int prev = 0;
        for (int x : nums) {
            int target = x - prev;
            auto it = lower_bound(primes.begin(), primes.end(), target);
            if (it != primes.begin()) {
                --it;
                x -= *it;
            }
            if (x <= prev) return false;
            prev = x;
        }
        return true;
    }
};
