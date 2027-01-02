#include <algorithm>
using namespace std;

class Solution {
    // first, first + 1, ...: count copies of first, plus the extras 0, 1, ..., count - 1.
    long long sumFrom(long long first, long long count) {
        return count * first + count * (count - 1) / 2;
    }

public:
    int minimumPossibleSum(int n, int target) {
        const long long MOD = 1000000007LL;
        long long low = min(n, target / 2);  // how many of 1, 2, 3, ... we take
        long long high = n - low;  // how many of target, target + 1, ... we take
        long long lowSum = sumFrom(1, low);
        long long highSum = sumFrom(target, high);
        long long total = lowSum + highSum;
        return (int)(total % MOD);
    }
};
