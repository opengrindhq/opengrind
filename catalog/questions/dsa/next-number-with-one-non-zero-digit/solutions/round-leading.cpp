#include <vector>
using namespace std;

class Solution {
public:
    long long nextOneDigitNumber(long long n) {
        long long p = 1;
        while (p <= n / 10) p *= 10;
        return (n / p + 1) * p;
    }
};
