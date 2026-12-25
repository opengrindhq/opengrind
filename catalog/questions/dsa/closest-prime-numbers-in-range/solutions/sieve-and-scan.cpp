#include <vector>
using namespace std;

class Solution {
public:
    vector<int> closestPrimes(int left, int right) {
        // isPrime[k] stays true until a smaller prime that divides k strikes it out.
        vector<bool> isPrime(right + 1, true);
        isPrime[0] = false;
        isPrime[1] = false;
        for (long long p = 2; p * p <= right; p++) {
            if (isPrime[p]) {
                long long square = p * p;
                for (long long multiple = square; multiple <= right; multiple += p) {
                    isPrime[multiple] = false;
                }
            }
        }
        // Only neighbouring primes can be closest. A strictly smaller gap replaces the best pair,
        // which keeps the first pair with that gap.
        vector<int> best = {-1, -1};
        int bestGap = -1;
        int previous = -1;
        for (int number = left; number <= right; number++) {
            if (!isPrime[number]) {
                continue;
            }
            if (previous != -1) {
                int gap = number - previous;
                if (bestGap == -1 || gap < bestGap) {
                    bestGap = gap;
                    best = {previous, number};
                }
            }
            previous = number;
        }
        return best;
    }
};
