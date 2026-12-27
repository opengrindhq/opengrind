#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int sumSubseqWidths(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        sort(nums.begin(), nums.end());
        int n = nums.size();
        vector<long long> power(n, 1);
        for (int k = 1; k < n; k++) power[k] = power[k - 1] * 2 % MOD;
        long long total = 0;
        for (int i = 0; i < n; i++) {
            long long largestIn = power[i];           // the i values before it are each in or out
            long long smallestIn = power[n - 1 - i];  // so are the values after it
            // Adding MOD keeps the difference from going below zero.
            long long added = nums[i] * ((largestIn - smallestIn + MOD) % MOD);
            total = (total + added) % MOD;
        }
        return (int)total;
    }
};
