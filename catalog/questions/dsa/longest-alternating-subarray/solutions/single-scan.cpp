#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int alternatingSubarray(vector<int>& nums) {
        int best = -1;
        int n = nums.size();
        int i = 0;
        while (i < n - 1) {
            int gap = nums[i + 1] - nums[i];
            if (gap != 1) {
                i++;
                continue;
            }
            // A run starts here: the steps go up by 1, down by 1, up by 1 and so on.
            int length = 2, step = -1, j = i + 1;
            while (j + 1 < n && nums[j + 1] - nums[j] == step) {
                length++;
                step = -step;
                j++;
            }
            best = max(best, length);
            i = j;
        }
        return best;
    }
};
