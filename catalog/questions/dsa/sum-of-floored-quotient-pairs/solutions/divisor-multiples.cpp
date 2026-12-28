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
        for (int m = top; m >= 1; m--) {
            long long above = atLeast[m + 1];
            atLeast[m] = above + count[m];
        }
        long long total = 0;
        for (int d = 1; d <= top; d++) {
            long long copies = count[d];
            if (copies == 0) continue;
            // The quotient x / d is how many multiples of d are at most x, so all the quotients by d
            // add up to the numbers that reach each multiple.
            long long s = 0;
            for (int multiple = d; multiple <= top; multiple += d) {
                long long reached = atLeast[multiple];
                s += reached;
            }
            long long share = (copies * s) % MOD;
            total = (total + share) % MOD;
        }
        return (int)total;
    }
};
