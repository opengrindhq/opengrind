#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxSlidingWindow(vector<int>& nums, int k) {
        vector<int> result;
        for (int start = 0; start + k <= (int)nums.size(); start++) {
            int end = start + k - 1;
            int best = start; // position of the largest number seen in this window
            for (int i = start + 1; i <= end; i++) {
                if (nums[i] > nums[best]) best = i;
            }
            result.push_back(nums[best]);
        }
        return result;
    }
};
