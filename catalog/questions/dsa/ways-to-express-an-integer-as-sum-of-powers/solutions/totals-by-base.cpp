#include <vector>
using namespace std;

class Solution {
public:
    int numberOfWays(int n, int x) {
        const long long MOD = 1000000007LL;
        vector<long long> ways(n + 1, 0);
        ways[0] = 1;  // the empty set makes 0
        for (long long base = 1;; base++) {
            long long power = 1;
            for (int k = 0; k < x; k++) power *= base;
            if (power > n) break;
            // Going down from the top total means each base is added at most once to any total.
            for (long long total = n; total >= power; total--) {
                long long rest = total - power;
                long long skip = ways[total];  // the sets without this base
                long long take = ways[rest];   // the sets with it
                ways[total] = (skip + take) % MOD;
            }
        }
        return (int)ways[n];
    }
};
