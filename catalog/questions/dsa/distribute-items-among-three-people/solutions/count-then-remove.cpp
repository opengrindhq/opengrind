#include <algorithm>
using namespace std;

class Solution {
public:
    long long countDistributions(int n) {
        if (n < 3) return 0;
        long long total = (long long)(n - 1) * (n - 2) / 2;
        long long low = n / 3 + 1;
        long long high = (n - 1) / 2;
        long long ties = max(0LL, high - low + 1);
        long long allEqual = (n % 3 == 0) ? 1 : 0;
        return total - 3 * ties - allEqual;
    }
};
