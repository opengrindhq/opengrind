#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarraySumAtMostK(vector<int>& nums, int k) {
        int best = 0;
        long long total = 0;
        vector<long long> values{0};
        vector<int> starts{0};
        for (int end = 1; end <= (int)nums.size(); end++) {
            total += nums[end - 1];
            long long pos = lower_bound(values.begin(), values.end(), total - k) - values.begin();
            if (pos < (long long)values.size()) best = max(best, end - starts[pos]);
            if (total > values.back()) {
                values.push_back(total);
                starts.push_back(end);
            }
        }
        return best;
    }
};
