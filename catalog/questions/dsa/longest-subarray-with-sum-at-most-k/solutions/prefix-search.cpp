#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarraySumAtMostK(vector<int>& nums, int k) {
        int best = 0;
        long long total = 0;
        vector<long long> values{0};  // kept totals, each higher than every total before it, so sorted
        vector<int> starts{0};        // the start position for each kept total
        for (int end = 1; end <= (int)nums.size(); end++) {
            total += nums[end - 1];
            long long target = total - k;  // the total at the start must be at least this
            // The earliest kept start that is high enough.
            int pos = lower_bound(values.begin(), values.end(), target) - values.begin();
            int length = 0;
            if (pos < (int)values.size()) {
                int start = starts[pos];
                length = end - start;
            }
            best = max(best, length);
            if (total > values.back()) {
                values.push_back(total);
                starts.push_back(end);
            }
        }
        return best;
    }
};
