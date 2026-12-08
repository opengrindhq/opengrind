#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findPrimePairs(int n) {
        vector<bool> isPrime(n + 1, true);
        for (long long p = 2; p * p <= n; p++) {
            if (isPrime[p]) {
                for (long long m = p * p; m <= n; m += p) isPrime[m] = false;
            }
        }
        vector<vector<int>> pairs;
        for (int x = 2; x <= n / 2; x++) {
            if (isPrime[x] && isPrime[n - x]) pairs.push_back({x, n - x});
        }
        return pairs;
    }
};
