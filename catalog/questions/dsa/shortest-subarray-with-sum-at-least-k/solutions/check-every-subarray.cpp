#include <vector>
using namespace std;

class Solution {
public:
    int shortestSubarray(vector<int>& nums, int k) {
        int n = nums.size();
        int best = -1;
        for (int start = 0; start < n; start++) {
            // A total can pass 32-bit limits, so use 64 bits.
            long long total = 0;
            // The length of the shortest run from this start that reaches k. 0 means none has.
            int length = 0;
            for (int end = start; end < n; end++) {
                total += nums[end];
                if (total >= k && length == 0) {
                    length = end - start + 1;
                }
            }
            if (length > 0 && (best == -1 || length < best)) {
                best = length;
            }
        }
        return best;
    }
};
