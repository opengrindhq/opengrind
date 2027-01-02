#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& nums) {
        int n = nums.size();
        vector<long long> beforeGcd(n), beforeLcm(n);
        long long allGcd = 0, allLcm = 1;
        for (int i = 0; i < n; i++) {
            // Store the pair for the numbers before nums[i], then take nums[i] in.
            beforeGcd[i] = allGcd;
            beforeLcm[i] = allLcm;
            allGcd = gcd(allGcd, (long long)nums[i]);
            allLcm = lcm(allLcm, (long long)nums[i]);
        }
        long long best = allGcd * allLcm;  // nothing dropped

        long long afterGcd = 0, afterLcm = 1;
        for (int i = n - 1; i >= 0; i--) {
            // Drop nums[i]: join the numbers before it with the numbers after it.
            long long g = gcd(beforeGcd[i], afterGcd);
            long long l = lcm(beforeLcm[i], afterLcm);
            long long score = g * l;
            best = max(best, score);
            afterGcd = gcd(afterGcd, (long long)nums[i]);
            afterLcm = lcm(afterLcm, (long long)nums[i]);
        }
        return best;
    }
};
