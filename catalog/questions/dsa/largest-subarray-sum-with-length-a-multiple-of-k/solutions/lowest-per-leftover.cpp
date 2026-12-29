#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSubarraySum(vector<int>& nums, int k) {
        vector<long long> lowest(k, LLONG_MAX);  // LLONG_MAX marks a leftover not seen yet
        lowest[0] = 0;
        long long prefix = 0, best = LLONG_MIN;
        for (int position = 1; position <= (int)nums.size(); position++) {
            prefix += nums[position - 1];
            int leftover = position % k;
            long long before = lowest[leftover];
            if (before != LLONG_MAX) {
                long long total = prefix - before;  // the best piece that ends here
                best = max(best, total);
            }
            lowest[leftover] = min(before, prefix);
        }
        return best;
    }
};
