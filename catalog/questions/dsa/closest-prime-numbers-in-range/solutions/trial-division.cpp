#include <vector>
using namespace std;

class Solution {
    bool isPrime(int n) {
        if (n < 2) {
            return false;
        }
        for (int d = 2; d * d <= n; d++) {
            int remainder = n % d;
            if (remainder == 0) {
                return false;
            }
        }
        return true;
    }

public:
    vector<int> closestPrimes(int left, int right) {
        vector<int> best = {-1, -1};
        int bestGap = -1;
        int previous = -1;
        for (int number = left; number <= right; number++) {
            if (!isPrime(number)) {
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
