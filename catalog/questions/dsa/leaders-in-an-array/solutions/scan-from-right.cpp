#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> leaders(vector<int>& nums) {
        vector<int> result;
        bool passedAny = false;
        int maxRight = 0;
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            if (!passedAny || nums[i] > maxRight) {
                result.push_back(nums[i]);
                maxRight = nums[i];
                passedAny = true;
            }
        }
        reverse(result.begin(), result.end());
        return result;
    }
};
