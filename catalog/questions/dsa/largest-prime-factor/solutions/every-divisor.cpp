#include <vector>
using namespace std;

class Solution {
    bool isPrime(int d) {
        if (d < 2) return false;
        for (int k = 2; k * k <= d; k++) {
            if (d % k == 0) return false;
        }
        return true;
    }

public:
    int largestPrimeFactor(int n) {
        for (int d = n; d > 1; d--) {
            if (n % d == 0 && isPrime(d)) return d;
        }
        return -1;
    }
};
