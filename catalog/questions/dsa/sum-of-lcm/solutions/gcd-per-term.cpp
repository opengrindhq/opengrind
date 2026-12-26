#include <numeric>
using namespace std;

class Solution {
public:
    long long sumOfLcm(int n) {
        long long total = 0;
        for (int i = 1; i <= n; i++) {
            int g = gcd(i, n);
            int rest = n / g;
            long long multiple = (long long) i * rest;
            total += multiple;
        }
        return total;
    }
};
