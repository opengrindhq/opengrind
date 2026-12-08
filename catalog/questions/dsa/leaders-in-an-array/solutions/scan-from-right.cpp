#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> leaders(vector<int>& nums) {
        vector<int> result;
        bool any = false;
        int best = 0;
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            if (!any || nums[i] > best) {
                result.push_back(nums[i]);
                best = nums[i];
                any = true;
            }
        }
        reverse(result.begin(), result.end());
        return result;
    }
};
