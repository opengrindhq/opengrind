#include <vector>
using namespace std;

class Solution {
public:
    int minSubArrayLen(int target, vector<int>& nums) {
        int count = nums.size();
        int best = 0;
        for (int start = 0; start < count; start++) {
            long long total = 0;
            for (int end = start; end < count; end++) {
                total += nums[end];
                if (total >= target) {
                    int length = end - start + 1;
                    if (best == 0 || length < best) {
                        best = length;
                    }
                    break;
                }
            }
        }
        return best;
    }
};
