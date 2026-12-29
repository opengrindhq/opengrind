#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int alternatingSubarray(vector<int>& nums) {
        int best = -1;
        int n = nums.size();
        for (int i = 0; i < n - 1; i++) {
            // Walk right while each step is the one due: up by 1, down by 1, up by 1 and so on.
            int length = 1, step = 1, j = i;
            while (j + 1 < n && nums[j + 1] - nums[j] == step) {
                length++;
                step = -step;
                j++;
            }
            if (length > 1) {
                best = max(best, length);
            }
        }
        return best;
    }
};
