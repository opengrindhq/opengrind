#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPrime(int x) {
        if (x < 2) return false;
        for (long long i = 2; i * i <= x; i++) {
            if (x % i == 0) return false;
        }
        return true;
    }

    vector<int> closestPrimes(int n) {
        vector<int> closest;
        int best = n + 1; // farther from n than 2 can be
        int x = 2;
        while (x - n <= best) { // past n, a number farther than the best can't win
            int gap = abs(x - n);
            bool prime = isPrime(x);
            if (prime && gap < best) {
                closest = {x};
                best = gap;
            } else if (prime) {
                closest.push_back(x);
            }
            x++;
        }
        return closest;
    }
};
