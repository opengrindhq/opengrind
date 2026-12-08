#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int sumOfFlooredPairs(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int top = *max_element(nums.begin(), nums.end());
        vector<long long> count(top + 2, 0), atLeast(top + 2, 0);
        for (int x : nums) count[x]++;
        for (int m = top; m >= 1; m--) atLeast[m] = atLeast[m + 1] + count[m];
        long long total = 0;
        for (int d = 1; d <= top; d++) {
            if (count[d] == 0) continue;
            // Summing the quotient of every number by d counts, for each multiple m of d, the numbers at least m.
            long long s = 0;
            for (int m = d; m <= top; m += d) s += atLeast[m];
            total = (total + (count[d] * s) % MOD) % MOD;
        }
        return (int)total;
    }
};
