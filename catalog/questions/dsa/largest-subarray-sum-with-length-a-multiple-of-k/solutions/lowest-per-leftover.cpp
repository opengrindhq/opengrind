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
            if (lowest[leftover] != LLONG_MAX) {
                best = max(best, prefix - lowest[leftover]);
            }
            lowest[leftover] = min(lowest[leftover], prefix);
        }
        return best;
    }
};
