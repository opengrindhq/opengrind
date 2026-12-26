#include <vector>
using namespace std;

class Solution {
public:
    int minimumSubarrayLength(vector<int>& nums, int k) {
        int best = -1;
        int n = (int)nums.size();
        for (int start = 0; start < n; start++) {
            int current = 0;
            for (int end = start; end < n; end++) {
                current |= nums[end];
                if (current >= k) {
                    int length = end - start + 1;
                    if (best == -1 || length < best) {
                        best = length;
                    }
                    // The OR never falls as the run grows, so this is the shortest good run from this start.
                    break;
                }
            }
        }
        return best;
    }
};
