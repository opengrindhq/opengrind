#include <vector>
using namespace std;

class Solution {
public:
    int minimumSubarrayLength(vector<int>& nums, int k) {
        int best = -1;
        int n = (int)nums.size();
        for (int start = 0; start < n; start++) {
            int value = 0;
            for (int end = start; end < n; end++) {
                value |= nums[end];
                if (value >= k) {
                    int length = end - start + 1;
                    if (best == -1 || length < best) best = length;
                    break;
                }
            }
        }
        return best;
    }
};
