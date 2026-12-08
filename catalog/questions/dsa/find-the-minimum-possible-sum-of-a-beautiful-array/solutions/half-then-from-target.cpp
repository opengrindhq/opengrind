#include <algorithm>
using namespace std;

class Solution {
public:
    int minimumPossibleSum(int n, int target) {
        const long long MOD = 1000000007LL;
        long long low = min((long long)n, (long long)target / 2);
        long long high = (long long)n - low;
        long long total = low * (low + 1) / 2 + high * target + high * (high - 1) / 2;
        return (int)(total % MOD);
    }
};
