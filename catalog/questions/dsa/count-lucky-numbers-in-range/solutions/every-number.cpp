#include <cmath>
using namespace std;

class Solution {
public:
    long long countLuckyNumbers(long long l, long long r) {
        long long count = 0;
        for (long long x = l; x <= r; x++) {
            long long root = (long long)sqrtl((long double)x);
            long long remainder = x % root;
            if (remainder == 0) count++;
        }
        return count;
    }
};
