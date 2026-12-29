#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findPrimePairs(int n) {
        // isPrime[k] stays true until a smaller prime that divides k strikes it out.
        vector<bool> isPrime(n + 1, true);
        isPrime[0] = isPrime[1] = false;
        for (int p = 2; p * p <= n; p++) {
            if (isPrime[p]) {
                // A multiple between p and p * p has a smaller prime factor, so it is already gone.
                int square = p * p;
                for (int multiple = square; multiple <= n; multiple += p) isPrime[multiple] = false;
            }
        }

        // Past half of n, the same pairs come back with x and y swapped.
        vector<vector<int>> pairs;
        for (int x = 2; x <= n / 2; x++) {
            int y = n - x;
            if (isPrime[x] && isPrime[y]) pairs.push_back({x, y});
        }
        return pairs;
    }
};
