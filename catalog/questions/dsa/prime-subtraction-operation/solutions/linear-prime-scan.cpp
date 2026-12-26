#include <vector>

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
            int chosen = 0;
            for (int k = (int)primes.size() - 1; k >= 0; k--) {
                if (primes[k] < target) {
                    chosen = primes[k];
                    break;
                }
            }
            x -= chosen;
            if (x <= prev) return false;
            prev = x;
        }
        return true;
    }
};
