#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumMinProduct(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        long long best = 0;
        for (int start = 0; start < n; start++) {
            long long smallest = nums[start];
            long long total = 0;
            for (int end = start; end < n; end++) {
                smallest = min(smallest, (long long)nums[end]);
                total += nums[end];
                long long product = smallest * total;
                best = max(best, product);
            }
        }
        return (int)(best % MOD);
    }
};
