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
        for (int i = 1; i < n; i++) power[i] = power[i - 1] * 2 % MOD;
        long long total = 0;
        for (int i = 0; i < n; i++) {
            long long ways = (power[i] - power[n - 1 - i] + MOD) % MOD;
            total = (total + nums[i] * ways) % MOD;
        }
        return (int)total;
    }
};
